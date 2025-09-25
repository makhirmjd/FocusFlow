using FocusFlow.Core.Application.Interfaces;
using FocusFlow.Core.Domain.Entities;

namespace FocusFlow.Core.Application.Services;

/// <summary>
/// Provides high-level queries for projects and related data.
/// </summary>
public class ProjectQueryService(IUnitOfWork unitOfWork)
{

    /// <summary>
    /// Gets all projects with tasks and tags included.
    /// </summary>
    public async Task<IReadOnlyList<Project>> GetAllWithTasksAndTagsAsync(CancellationToken ct = default)
    {
        // using the specialized repository
        return await unitOfWork.Projects.GetAllWithTagsAsync(ct);
    }

    /// <summary>
    /// Gets a single project with tasks and subtasks.
    /// </summary>
    public async Task<Project?> GetProjectDetailsAsync(Guid projectId, CancellationToken ct = default)
    {
        return await unitOfWork.Projects.GetWithTasksAsync(projectId, ct);
    }
}
