using System.Linq.Expressions;

namespace Chat.Api.Application.Repositories;

public interface IRepositoryBase<T, in TId> : IQueryable<T>
{
    IQueryable<T> GetAllAsQueryable(bool asNoTracking = false);
    Task<T?> GetByIdAsync(TId id, bool asNoTracking = false);
    Task<T> AddAsync(T entity); 
    Task AddRangeAsync(params T[] entities);
    Task<T> UpdateAsync(T entity);
    Task UpdateRangeAsync(params T[] entities);
    Task<int> UpdateAsync(Expression<Func<T, bool>> predicate, Action<T> updateAction);
    Task<T> RemoveAsync(T entity);
    Task RemoveRangeAsync(params T[] entity);
    Task<bool> ExistsAsync(TId id);
    Task ExistsOrThrowsNotFoundException(TId id);
    Task<T> GetByIdOrThrowsNotFoundException(TId id);

    /// <summary>
    /// Gets next value of given named sequence
    /// </summary>
    /// <param name="name">Sequence name</param>
    /// <param name="schemaName">Sequence's schema name</param>
    /// <returns></returns>
    Task<TValue?> GetNextSequenceValue<TValue>(string name, string? schemaName) where TValue : struct;
    Task<int> SaveChangesAsync();
}
