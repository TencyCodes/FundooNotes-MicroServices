namespace LabelService.Domain.Common;

// Shared base for all entities
// Provides identity + audit tracking
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; protected set; }

    protected void MarkUpdated()
    {
        // Centralized update tracking
        UpdatedAt = DateTime.UtcNow;
    }
}