using FocusFlow.Core.Domain.Entities;

namespace FocusFlow.Core.Application.Interfaces;

/// <summary>
/// Unit of Work contract for coordinating repository operations
/// under a single transaction.
/// </summary>
public interface IUnitOfWork : IAsyncDisposable
{
    IProjectRepository Projects { get; }
    IRepository<TaskItem> Tasks { get; }
    IRepository<Subtask> Subtasks { get; }
    IRepository<Tag> Tags { get; }
    IRepository<Comment> Comments { get; }
    IRepository<UserAssignment> UserAssignments { get; }

    /// <summary>
    /// Commits all changes in a single transaction.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
