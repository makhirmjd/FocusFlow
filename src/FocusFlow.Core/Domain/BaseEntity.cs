namespace FocusFlow.Core.Domain;

/// <summary>
/// Base class for all entities in the domain.
/// Provides a strongly-typed Id and equality logic.
/// </summary>
public abstract class BaseEntity<TId> where TId : notnull
{
    public TId Id { get; protected set; } = default!;
    public override bool Equals(object? obj)
    {
        if (obj is not BaseEntity<TId> other || GetType() != obj.GetType())
            return false;
        if (ReferenceEquals(this, other))
            return true;
        if (Id.Equals(default(TId)) || other.Id.Equals(default(TId)))
            return false;
        return Id.Equals(other.Id);
    }
    public override int GetHashCode() => Id.Equals(default(TId)) ? base.GetHashCode() : Id.GetHashCode();
    public static bool operator ==(BaseEntity<TId>? left, BaseEntity<TId>? right) => left?.Equals(right) ?? right is null;
    public static bool operator !=(BaseEntity<TId>? left, BaseEntity<TId>? right) => !(left == right);
}
