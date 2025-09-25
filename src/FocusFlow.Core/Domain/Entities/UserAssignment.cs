namespace FocusFlow.Core.Domain.Entities;

/// <summary>
/// Represents an assignment of a user to a TaskItem or Subtask.
/// </summary>
public class UserAssignment : BaseAuditableEntity<Guid>
{
    // EF Core requires a parameterless constructor
    protected UserAssignment() { }

    public UserAssignment(Guid userId, string userDisplayName, Guid? taskItemId = null, Guid? subtaskId = null)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        UserDisplayName = userDisplayName;
        TaskItemId = taskItemId;
        SubtaskId = subtaskId;
    }

    /// <summary>
    /// The unique user identifier (can later be mapped to Entra ID).
    /// </summary>
    public Guid UserId { get; private set; }

    /// <summary>
    /// A friendly name for display (will be auto-filled from Entra later).
    /// </summary>
    public string UserDisplayName { get; private set; } = string.Empty;

    // Navigation
    public Guid? TaskItemId { get; private set; }
    public TaskItem? TaskItem { get; private set; }

    public Guid? SubtaskId { get; private set; }
    public Subtask? Subtask { get; private set; }
}
