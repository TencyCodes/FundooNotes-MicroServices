namespace NotesService.Domain.Common;

// Base entity shared across domain objects
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();

    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; protected set; }

    // Centralized update tracking
    protected void MarkUpdated()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}