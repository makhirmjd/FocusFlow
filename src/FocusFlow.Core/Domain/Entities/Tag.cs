namespace FocusFlow.Core.Domain.Entities;


/// <summary>
/// Represents a tag that can categorize projects or tasks.
/// </summary>
public class Tag : BaseAuditableEntity<Guid>
{
    // EF Core requires a parameterless constructor
    protected Tag() { }

    public Tag(string name, string colorHex)
    {
        Id = Guid.NewGuid();
        Name = name;
        ColorHex = colorHex;
    }

    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Hex code for tag color (e.g., #FF0000 for red).
    /// </summary>
    public string ColorHex { get; private set; } = "#000000";

    // Many-to-many navigation
    public ICollection<Project> Projects { get; private set; } = [];
    public ICollection<TaskItem> Tasks { get; private set; } = [];
}
