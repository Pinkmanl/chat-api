using Chat.Api.Application.Repositories;
using Chat.Api.Domain.Entities.Common;
using Chat.Api.Infrastructure.Extensions;
using Chat.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Linq.Expressions;

namespace Chat.Api.Infrastructure.Repositories;

public class RepositoryBase<T, TId>(AppDbContext dbContext) : IRepositoryBase<T, TId>, IAsyncEnumerable<T>
    where T : ModelBase<TId>
    where TId : struct
{
    public Task<T?> GetByIdAsync(TId id, bool asNoTracking = false)
    {
        return this.GetAllAsQueryable(asNoTracking).GetByIdAsync(id);
    }

    public async Task<T> AddAsync(T entity)
    {
        var addedEntityEntry = await dbContext
            .Set<T>()
            .AddAsync(entity);

        await this.SaveChangesAsync();  

        return addedEntityEntry.Entity;
    }

    public async Task<T> UpdateAsync(T entity)
    {
        var updatedEntityEntry = dbContext
            .Set<T>()
            .Update(entity);

        await this.SaveChangesAsync();

        return updatedEntityEntry.Entity;
    }

    public async Task AddRangeAsync(params T[] entities)
    {
        dbContext
            .Set<T>()
            .AddRange(entities);

        await this.SaveChangesAsync();
    }

    public async Task UpdateRangeAsync(params T[] entities)
    {
        dbContext
            .Set<T>()
            .UpdateRange(entities);

        await this.SaveChangesAsync();
    }

    public async Task<T> RemoveAsync(T entity)
    {
        var removedEntityEntry = dbContext
            .Set<T>()
            .Remove(entity);

        await this.SaveChangesAsync();

        return removedEntityEntry.Entity;
    }

    public async Task RemoveRangeAsync(params T[] entity)
    {
        dbContext
            .Set<T>()
            .RemoveRange(entity);

        await this.SaveChangesAsync();
    }

    public Task<bool> ExistsAsync(TId id)
    {
        return this.AsQueryable().ExistsAsync(id);
    }

    public Task ExistsOrThrowsNotFoundException(TId id)
    {
        return this.AsQueryable().ExistsOrThrowsNotFoundException(id);
    }

    public Task<T> GetByIdOrThrowsNotFoundException(TId id)
    {
        return this.AsQueryable().GetByIdOrThrowsNotFoundException(id);
    }

    public async Task<TValue?> GetNextSequenceValue<TValue>(string name, string? schemaName = null)
        where TValue : struct
    {
        var seqName = $"{schemaName ?? "public"}.{name}";
        var res = await dbContext.Database
            .SqlQuery<TValue>($"select nextval('{seqName}') as \"Value\"")
            .FirstOrDefaultAsync();

        return res;
    }

    private async Task SaveChangesAsync() => await dbContext.SaveChangesAsync();

    public IEnumerator<T> GetEnumerator()
    {
        return this
            .GetAllAsQueryable()
            // ReSharper disable once NotDisposedResourceIsReturned
            .GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return this.GetEnumerator();
    }

    public Type ElementType
    {
        get => this.GetAllAsQueryable().ElementType;
    }

    public Expression Expression
    {
        get => this.GetAllAsQueryable().Expression;
    }

    public IQueryProvider Provider
    {
        get => this.GetAllAsQueryable().Provider;
    }

    public IQueryable<T> GetAllAsQueryable(bool asNoTracking = false)
    {
        if (asNoTracking)
        {
            return dbContext
                .Set<T>()
                .AsNoTracking();
        }

        return dbContext
            .Set<T>();
    }

    public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default) =>
        dbContext
            .Set<T>()
            .GetAsyncEnumerator(cancellationToken);

    public async Task<int> UpdateAsync(
        Expression<Func<T, bool>> predicate,
        Action<T> updateAction)
    {
        var entities = await dbContext.Set<T>().Where(predicate).ToListAsync();

        foreach (var entity in entities)
        {
            updateAction(entity);
        }

        return await dbContext.SaveChangesAsync();
    }

    async Task<int> IRepositoryBase<T, TId>.SaveChangesAsync() =>
         await dbContext.SaveChangesAsync();
}