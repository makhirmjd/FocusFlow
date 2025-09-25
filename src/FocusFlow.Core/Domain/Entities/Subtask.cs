namespace FocusFlow.Core.Domain.Entities;

/// <summary>
/// Represents a subtask that belongs to a TaskItem.
/// </summary>
public class Subtask : BaseAuditableEntity<Guid>
{
    // EF Core requires a parameterless constructor
    protected Subtask() { }

    public Subtask(string title, Guid taskItemId, string? description = null)
    {
        Id = Guid.NewGuid();
        Title = title;
        TaskItemId = taskItemId;
        Description = description;
        IsCompleted = false;
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsCompleted { get; private set; }

    // Navigation back to TaskItem
    public Guid TaskItemId { get; private set; }
    public TaskItem? TaskItem { get; private set; }

    // Domain behavior
    public void MarkComplete()
    {
        if (IsCompleted)
            throw new InvalidOperationException("Subtask is already completed.");

        IsCompleted = true;
    }

    public void UpdateDetails(string newTitle, string? description)
    {
        if (!string.IsNullOrWhiteSpace(newTitle))
            Title = newTitle;

        Title = newTitle;
        Description = description;
    }
}
