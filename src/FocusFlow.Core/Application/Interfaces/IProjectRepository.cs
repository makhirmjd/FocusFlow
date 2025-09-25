using FocusFlow.Core.Domain.Entities;

namespace FocusFlow.Core.Application.Interfaces;


/// <summary>
/// Specialized repository for Project aggregate root.
/// </summary>
public interface IProjectRepository : IRepository<Project>
{
    /// <summary>
    /// Gets a project with its tasks and subtasks included.
    /// </summary>
    Task<Project?> GetWithTasksAsync(Guid projectId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all projects with their tags included.
    /// </summary>
    Task<IReadOnlyList<Project>> GetAllWithTagsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds projects by name (case insensitive).
    /// </summary>
    Task<IReadOnlyList<Project>> FindByNameAsync(string name, CancellationToken cancellationToken = default);
}
