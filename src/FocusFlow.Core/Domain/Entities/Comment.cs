namespace FocusFlow.Core.Domain.Entities;

/// <summary>
/// Represents a comment made on a task or subtask.
/// </summary>
public class Comment : BaseAuditableEntity<Guid>
{
    // EF Core requires a parameterless constructor
    protected Comment() { }

    public Comment(string content, Guid userId, string userDisplayName, Guid? taskItemId = null, Guid? subtaskId = null)
    {
        Id = Guid.NewGuid();
        Content = content;
        UserId = userId;
        UserDisplayName = userDisplayName;
        TaskItemId = taskItemId;
        SubtaskId = subtaskId;
    }

    public string Content { get; private set; } = string.Empty;

    public Guid UserId { get; private set; }
    public string UserDisplayName { get; private set; } = string.Empty;

    // Navigation
    public Guid? TaskItemId { get; private set; }
    public TaskItem? TaskItem { get; private set; }

    public Guid? SubtaskId { get; private set; }
    public Subtask? Subtask { get; private set; }
}
