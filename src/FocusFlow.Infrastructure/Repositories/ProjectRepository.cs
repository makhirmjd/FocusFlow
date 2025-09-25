using FocusFlow.Core.Application.Interfaces;
using FocusFlow.Core.Domain.Entities;
using FocusFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FocusFlow.Infrastructure.Repositories;

/// <summary>
/// EF Core repository for Project aggregate root with custom queries.
/// </summary>
public class ProjectRepository(FocusFlowDbContext context) : EfRepository<Project>(context), IProjectRepository
{
    readonly FocusFlowDbContext context = context;
    public async Task<Project?> GetWithTasksAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await context.Projects
            .Include(p => p.Tasks)
                .ThenInclude(t => t.Subtasks)
            .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
    }

    public async Task<IReadOnlyList<Project>> GetAllWithTagsAsync(CancellationToken cancellationToken = default)
    {
        return await context.Projects
            .Include(p => p.Tasks)
            .Include(p => p.Tags)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Project>> FindByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await context.Projects
            .Where(p => EF.Functions.Like(p.Name.ToLower(), $"%{name.ToLower()}%"))
            .ToListAsync(cancellationToken);
    }
}
