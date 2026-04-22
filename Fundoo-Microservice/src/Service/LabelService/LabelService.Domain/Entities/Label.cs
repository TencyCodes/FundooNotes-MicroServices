using LabelService.Domain.Common;
using LabelService.Domain.ValueObjects;

namespace LabelService.Domain.Entities;

public class Label : BaseEntity
{
    // Ownership boundary → labels belong to a specific user
    public Guid UserId { get; private set; }

    public LabelName Name { get; private set; }

    // Constructor enforces valid state
    public Label(Guid userId, string name)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required");

        UserId = userId;

        // Value object handles validation
        Name = LabelName.Create(name);
    }

    // Change label name (domain behavior)
    public void Rename(string newName)
    {
        Name = LabelName.Create(newName);

        // Track modification
        MarkUpdated();
    }
}