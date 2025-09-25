namespace FocusFlow.Core.Domain.Entities;

/// <summary>
/// Represents a project that groups tasks in FocusFlow.
/// </summary>
public class Project : BaseAuditableEntity<Guid>
{
    private readonly List<TaskItem> tasks = [];

    // EF Core requires a parameterless constructor
    protected Project() { }

    public Project(string name, string? description = default)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
    }

    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    // Navigation for Tasks
    public IReadOnlyCollection<TaskItem> Tasks => tasks.AsReadOnly();

    // Navigation for tags (many-to-many)
    public ICollection<Tag> Tags { get; private set; } = [];

    // Domain Behaviors
    public void AddTask(TaskItem task)
    {
        ArgumentNullException.ThrowIfNull(task);
        tasks.Add(task);
    }

    public void AddTag(Tag tag)
    {
        ArgumentNullException.ThrowIfNull(tag);
        if (!Tags.Contains(tag))
            Tags.Add(tag);
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Project name cannot be empty.", nameof(newName));
        Name = newName;
    }
}
