using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Chat.Api.Domain.Models;
using Chat.Api.Domain.Entities.Common;
using Chat.Api.Domain.Exceptions;
using Chat.Api.Domain.Abstractions;

namespace Chat.Api.Infrastructure.Extensions;

public static class QueryableExtensions
{
    public static async Task<T?> GetByIdAsync<T, TId>(this IQueryable<T> queryable, TId id)
        where T : ModelBase<TId> where TId : struct
    {
        return await queryable
            .FirstOrDefaultAsync(x => x.Id.Equals(id));
    }

    public static Task<bool> ExistsAsync<T, TId>(this IQueryable<T> queryable, TId id)
        where T : ModelBase<TId> where TId : struct
    {
        return queryable.AnyAsync(x => x.Id.Equals(id));
    }

    public static async Task ExistsOrThrowsNotFoundException<T, TId>(this IQueryable<T> queryable, TId id)
        where T : ModelBase<TId> where TId : struct
    {
        if (!await queryable.ExistsAsync(id))
            throw new NotFoundException($"{typeof(T).Name} not found by {id}");
    }

    public static async Task<T> GetByIdOrThrowsNotFoundException<T, TId>(this IQueryable<T> queryable, TId id)
        where T : ModelBase<TId> where TId : struct
    {
        var entity = await queryable.GetByIdAsync(id);
        NotFoundException.ThrowIfNull(entity, $"{typeof(T).Name} not found by {id}");
        return entity!;
    }
    
    public static async Task<PagedList<T>> GetByDataQueryAsync<T>(
        this IQueryable<T> queryable,
        DataQueryRequest query)
    {
        var filtered = queryable
            .FilterByExpressions(query.FilteringExpression);

        int total = await filtered.CountAsync();
       
        return new PagedList<T>(await filtered
            .Sort(query)
            .Page(query.PageIndex, query.PageSize)
            .ToListAsync(), total, query.PageIndex, query.PageSize);
    }
    
    private static readonly List<string> ExpressionsList = new()
    {
        "==",
        "!=",
        "<>",
        ">>",
        "<<",
        "<=",
        ">=",
        "$$",
        "$%",
        "%$",
        "@@"
    };
    
    /// <summary>
    ///     Filter by expressions
    /// </summary>
    /// <param name="queryable"></param>
    /// <param name="expressions">
    /// an expression is [PropertyName][==, !=, <> >>, <<, <=, >=]
    /// </param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    private static IQueryable<T> FilterByExpressions<T>(
        this IQueryable<T> queryable,
        List<string>? expressions)
    {
        if (expressions?.DefaultIfEmpty() == null)
            return queryable;

        foreach (var expressionStr in expressions)
        {
            var splitted = expressionStr.Split(ExpressionsList.ToArray(), StringSplitOptions.RemoveEmptyEntries);
            var expressionStrType = expressionStr.Substring(splitted[0].Length, 2);

            if (splitted.Length < 2 || !ExpressionsList.Contains(expressionStrType))
                continue;

            var filterData = new { PropertyPath = splitted[0], Value = splitted[1] };

            // Support navigation properties (e.g., Parent.Child.Property)
            var propertyPathParts = filterData.PropertyPath.Split('.');
            Expression propertyAccess = Expression.Parameter(typeof(T), "x");
            var parameter = (ParameterExpression)propertyAccess;

            foreach (var part in propertyPathParts)
            {
                var property = propertyAccess.Type.GetProperty(part, BindingFlags.Instance | BindingFlags.Public | BindingFlags.IgnoreCase);
                if (property is null)
                    throw new Exception($"Property '{part}' not found in type '{propertyAccess.Type.Name}'");

                propertyAccess = Expression.MakeMemberAccess(propertyAccess, property);
            }

            var ilikeMethod = typeof(NpgsqlDbFunctionsExtensions)
                .GetMethod("ILike", new[] { typeof(DbFunctions), typeof(string), typeof(string) })!;

            var efFunctions = Expression.Constant(EF.Functions);

            object? rightActualTyped = filterData.Value;
            var propertyType = propertyAccess.Type;

            if (propertyType == typeof(TimeOnly))
            {
                if (TimeOnly.TryParse(filterData.Value, out var parsedTime))
                {
                    rightActualTyped = parsedTime.ToTimeSpan();
                    
                    propertyAccess = Expression.Call(propertyAccess, typeof(TimeOnly).GetMethod("ToTimeSpan")!);
                }
                else
                {
                    throw new ArgumentException($"Invalid TimeOnly value: {filterData.Value}");
                }
            }
            else if (propertyType.IsValueType)
            {
                if (string.IsNullOrEmpty(filterData.Value))
                    rightActualTyped = Activator.CreateInstance(propertyType);
                else
                {
                    var nullableUnderlying = Nullable.GetUnderlyingType(propertyType);
                    if (nullableUnderlying is not null)
                    {
                        rightActualTyped = Convert.ChangeType(filterData.Value, nullableUnderlying);
                    }
                    else
                    {
                        rightActualTyped = Convert.ChangeType(filterData.Value, propertyType);
                    }
                }
            }
            
            var isMlf = propertyType == typeof(MultiLanguageField);
            
            var right = Expression.Constant(rightActualTyped,
                Nullable.GetUnderlyingType(propertyType) is not null
                    ? typeof(Nullable<>).MakeGenericType(rightActualTyped?.GetType()!)
                    : rightActualTyped?.GetType()!);

            Expression switchedExpression = expressionStrType switch
            {
                "!=" => Expression.NotEqual(propertyAccess, right),
                "<>" => Expression.NotEqual(propertyAccess, right),
                ">=" => Expression.GreaterThanOrEqual(propertyAccess, right),
                "<=" => Expression.LessThanOrEqual(propertyAccess, right),
                "<<" => Expression.LessThan(propertyAccess, right),
                ">>" => Expression.GreaterThan(propertyAccess, right),
                "==" => Expression.Equal(propertyAccess, right),
                "$$" => isMlf
                    ? MakeMultiLanguageFieldContains(propertyAccess, ilikeMethod, efFunctions, filterData.Value,
                        expressionStrType)
                    : Expression.Call(ilikeMethod, efFunctions, propertyAccess, Expression.Constant($"%{filterData.Value}%")),
                "$%" => Expression.Call(ilikeMethod, efFunctions, propertyAccess, Expression.Constant($"{filterData.Value}%")),
                "%$" => Expression.Call(ilikeMethod, efFunctions, propertyAccess, Expression.Constant($"%{filterData.Value}")),
                _ => Expression.Equal(propertyAccess, right)
            };

            var predicate = Expression.Lambda<Func<T, bool>>(switchedExpression, parameter);
            queryable = queryable.Where(predicate);
        }

        return queryable;
    }

    
    private static Expression MakeMultiLanguageFieldContains(Expression left, MethodInfo? ilikeMethod,
        Expression efFunctions, string value, string expressionStrType)
    {
        var ru = Expression.MakeMemberAccess(left, typeof(MultiLanguageField).GetProperty("Ru")!);
        var uz = Expression.MakeMemberAccess(left, typeof(MultiLanguageField).GetProperty("Uz")!);
        var en = Expression.MakeMemberAccess(left, typeof(MultiLanguageField).GetProperty("En")!);
        var cyrl = Expression.MakeMemberAccess(left, typeof(MultiLanguageField).GetProperty("Cyrl")!);

        Expression rightExpression = Expression.Constant(expressionStrType switch
        {
            "$$" => $"%{value}%",
            "$%" => $"{value}%",
            "%$" => $"%{value}",
            _ => $"%{value}%"
        });

        var uzILike = Expression.Call(ilikeMethod!, efFunctions, uz, rightExpression);
        var ruILike = Expression.Call(ilikeMethod!, efFunctions, ru, rightExpression);
        var enILike = Expression.Call(ilikeMethod!, efFunctions, en, rightExpression);
        var cyrlILike = Expression.Call(ilikeMethod!, efFunctions, cyrl, rightExpression);


        return Expression.Or(uzILike, Expression.Or(ruILike, Expression.Or(enILike, cyrlILike)));
    }
    
    private static IQueryable<T> Sort<T>(
        this IQueryable<T> queryable,
        DataQueryRequest query)
    {
        var sortData = new { PropertyName = query.SortPropName, Direction = query.SortDirection };
        if (sortData.PropertyName is null)
            return queryable;
        var property = typeof(T).GetProperties().FirstOrDefault(x =>
            x.Name.Equals(sortData.PropertyName, StringComparison.InvariantCultureIgnoreCase));

        // ReSharper disable once ConvertTypeCheckPatternToNullCheck
        if (property is not PropertyInfo)
            throw new Exception($"{sortData.PropertyName} named property not found");

        var parameter = Expression.Parameter(typeof(T), "x");

        var lambda = (Expression<Func<T, object>>)Expression
            .Lambda(
                Expression.Convert(Expression.MakeMemberAccess(parameter, property), typeof(object)),
                parameter
            );

        return queryable.Provider
            .CreateQuery<T>(Expression.Call(
                typeof(Queryable),
                sortData.Direction == SortDirection.Ascending ? "OrderBy" : "OrderByDescending",
                new[] { queryable.ElementType, typeof(object) },
                queryable.Expression, lambda));
    }
    
    private static IQueryable<T> Page<T>(
        this IQueryable<T> queryable,
        int pageIndex,
        int pageSize)
    {
        if (pageIndex <= 0 || pageSize <= 0)
            return queryable;

        // Apply pagination (Skip and Take)
        return queryable
            .Skip((pageIndex - 1) * pageSize) // Skip the previous pages
            .Take(pageSize); // Take the requested number of items for this page
    }

    public static IQueryable<TOutput> LeftJoin2<TLeft, TRight, TKey, TOutput>(
        this IQueryable<TLeft> left,
        IEnumerable<TRight> right,
        Expression<Func<TLeft, TKey>> leftKey,
        Expression<Func<TRight, TKey>> rightKey,
        Expression<Func<TLeft, TRight?, TOutput>> join)
    {
        var paramJ = Expression.Parameter(typeof(LeftJoinInternal<TLeft, TRight>));
        var paramR = Expression.Parameter(typeof(TRight));
        var body = Expression.Invoke(join, Expression.Field(paramJ, "L"), paramR);
        var l = Expression.Lambda<Func<LeftJoinInternal<TLeft, TRight>, TRight, TOutput>>(body, paramJ, paramR);

        return left
            .GroupJoin(right, leftKey, rightKey, (left1, r) => new LeftJoinInternal<TLeft, TRight> { L = left1, R = r })
            .SelectMany(j => j.R.DefaultIfEmpty()!, l);
    }

    private sealed class LeftJoinInternal<TLeft, TRight>
    {
        public TLeft L = default!;
        public IEnumerable<TRight> R = default!;
    }
}
