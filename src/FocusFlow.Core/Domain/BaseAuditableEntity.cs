namespace FocusFlow.Core.Domain;

/// <summary>
/// Base entity with auditing fields for creation and updates.
/// These will be auto-filled by EF Core interceptors.
/// </summary>
/// <typeparam name="TId"></typeparam>
public abstract class BaseAuditableEntity<TId> : BaseEntity<TId>
    where TId : notnull
{
    public DateTimeOffset CreatedAt { get; protected set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; protected set; } = DateTimeOffset.UtcNow;

    public string? CreatedBy { get; protected set; }
    public string? UpdatedBy { get; protected set; }

    // Called when the entity is first persisted
    public void TouchCreated(string? user = null)
    {
        var now = DateTimeOffset.UtcNow;
        CreatedAt = now;
        UpdatedAt = now;
        CreatedBy = user;
        UpdatedBy = user;
    }

    // Called on each modification
    public void TouchUpdated(string? user = null)
    {
        UpdatedAt = DateTimeOffset.UtcNow;
        UpdatedBy = user;
    }
}
