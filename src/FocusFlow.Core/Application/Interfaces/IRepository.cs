using FocusFlow.Core.Domain;

namespace FocusFlow.Core.Application.Interfaces;

/// <summary>
/// Generic repository interface for aggregate roots.
/// Provides basic CRUD and query operations.
/// </summary>
public interface IRepository<T> where T : BaseEntity<Guid>
{
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> ListAsync(CancellationToken cancellationToken = default);

    Task AddAsync(T entity, CancellationToken cancellationToken = default);

    Task UpdateAsync(T entity, CancellationToken cancellationToken = default);

    Task DeleteAsync(T entity, CancellationToken cancellationToken = default);
}
