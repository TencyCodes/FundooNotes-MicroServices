using LabelService.Domain.Common;

namespace LabelService.Domain.Entities;

public class NoteLabelMapping : BaseEntity
{
    public Guid NoteId { get; private set; }   // Note from Notes Service
    public Guid LabelId { get; private set; }  // Label from this service
    public Guid UserId { get; private set; }   // Ownership validation

    public NoteLabelMapping(Guid noteId, Guid labelId, Guid userId)
    {
        // Validate all IDs
        if (noteId == Guid.Empty)
            throw new ArgumentException("NoteId required");

        if (labelId == Guid.Empty)
            throw new ArgumentException("LabelId required");

        if (userId == Guid.Empty)
            throw new ArgumentException("UserId required");

        NoteId = noteId;
        LabelId = labelId;
        UserId = userId;
    }
}