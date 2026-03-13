using Chat.Api.Application.Helpers;
using Chat.Api.Domain.Attributes;
using Chat.Api.Domain.Entities;
using Chat.Api.Domain.Entities.Common;
using Chat.Api.Domain.Enums;
using Chat.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Drawing;
using System.Reflection;

namespace Chat.Api.Infrastructure.Extensions;

public static class DbContextExtensions
{
    public delegate void EnumEntityMapBuilder<in T>(T entity, string key, int value);

    public static async Task MapEnumToEntityAsync<TEntity, TEnum>(
        this DbContext context,
        EnumEntityMapBuilder<TEntity> builder
    )
        where TEntity : ReferenceModelBase<int>
        where TEnum : Enum
    {
        var set = context.Set<TEntity>();

        ArgumentNullException.ThrowIfNull(set);

        var values = Enum.GetValues(typeof(TEnum)).Cast<object>();

        EnumGroupAttribute? group = default!;
        foreach (var helper in values)
        {
            if (!await set.AnyAsync(x => x.Id == (int)helper))
            {
                var entity = Activator.CreateInstance<TEntity>();
                var attr = typeof(TEnum).GetMember(helper.ToString()!).FirstOrDefault()
                    ?.GetCustomAttribute<EnumGroupAttribute>();

                group = attr ?? group;

                entity.GroupName = group?.GroupName ?? "Default";
                entity.Id = (int)helper;

                builder(entity, helper.ToString()!, (int)helper);
                entity.IsSystemDefined = true;

                set.Add(entity);
            }
        }

        await context.SaveChangesAsync();
    }
}