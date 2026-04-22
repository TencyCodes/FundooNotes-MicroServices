namespace CollaborationService.Domain.Common
{

// Base entity for consistency across domain
// Provides identity + audit tracking
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; protected set; }

    protected void MarkUpdated()
    {
        // Central place to track modifications
        UpdatedAt = DateTime.UtcNow;
    }
}
}
