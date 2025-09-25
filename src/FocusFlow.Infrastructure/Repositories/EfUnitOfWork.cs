using FocusFlow.Core.Application.Interfaces;
using FocusFlow.Core.Domain.Entities;
using FocusFlow.Infrastructure.Persistence;

namespace FocusFlow.Infrastructure.Repositories;

/// <summary>
/// EF Core implementation of Unit of Work pattern.
/// Coordinates repositories under a single DbContext.
/// </summary>
public class EfUnitOfWork(FocusFlowDbContext context) : IUnitOfWork
{
    private readonly FocusFlowDbContext context = context;

    public IProjectRepository Projects { get; } = new ProjectRepository(context);
    public IRepository<TaskItem> Tasks { get; } = new EfRepository<TaskItem>(context);
    public IRepository<Subtask> Subtasks { get; } = new EfRepository<Subtask>(context);
    public IRepository<Tag> Tags { get; } = new EfRepository<Tag>(context);
    public IRepository<Comment> Comments { get; } = new EfRepository<Comment>(context);
    public IRepository<UserAssignment> UserAssignments { get; } = new EfRepository<UserAssignment>(context);

    /// <summary>
    /// Commit all changes as a single transaction.
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await context.SaveChangesAsync(cancellationToken);
    }

    public async ValueTask DisposeAsync()
    {
        await context.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
