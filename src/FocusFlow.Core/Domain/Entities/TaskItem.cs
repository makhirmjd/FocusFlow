namespace FocusFlow.Core.Domain.Entities;

/// <summary>
/// Represents a task within a project.
/// </summary>
public class TaskItem : BaseAuditableEntity<Guid>
{
    private readonly List<Subtask> subtasks = [];
    private readonly List<Tag> tags = [];

    // EF Core requires a parameterless constructor
    protected TaskItem() { }

    public TaskItem(string title, DateTimeOffset? duDate = default, string? description = default)
    {
        Id = Guid.NewGuid();
        Title = title;
        DueDate = duDate;
        Description = description;
        IsCompleted = false;
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTimeOffset? DueDate { get; private set; }
    public bool IsCompleted { get; private set; }

    // Navigation back to project
    public Guid ProjectId { get; private set; }
    public Project? Project { get; private set; }

    // Navigation for Subtasks
    public IReadOnlyCollection<Subtask> Subtasks => subtasks.AsReadOnly();

    // Navigation for tags (many-to-many)
    public ICollection<Tag> Tags { get; private set; } = [];

    // Domain Behaviors

    public void AddSubtask(Subtask subtask)
    {
        ArgumentNullException.ThrowIfNull(subtask);
        subtasks.Add(subtask);
    }

    public void AddTag(Tag tag)
    {
        ArgumentNullException.ThrowIfNull(tag);
        if (!tags.Contains(tag))
            tags.Add(tag);
    }

    public void MarkAsCompleted()
    {
        if (IsCompleted)
            throw new InvalidOperationException("Task is already completed.");
        IsCompleted = true;
    }

    public void UpdateDetails(string? newTitle = null, string? newDescription = default, DateTimeOffset? newDueDate = default)
    {
        if (!string.IsNullOrWhiteSpace(newTitle))
            Title = newTitle;
        if (newDescription != null)
            Description = newDescription;
        DueDate = newDueDate;
    }
}
