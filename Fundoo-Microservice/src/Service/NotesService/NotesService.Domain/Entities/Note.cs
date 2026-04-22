using NotesService.Domain.Common;
using NotesService.Domain.Enums;
using NotesService.Domain.ValueObjects;

namespace NotesService.Domain.Entities;

public class Note : BaseEntity
{
    // Ownership → critical for multi-user system
    public Guid UserId { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Content { get; private set; } = string.Empty;

    public NoteStatus Status { get; private set; } = NoteStatus.Active;

    public bool IsPinned { get; private set; } = false;

    public NoteColor Color { get; private set; } = NoteColor.Create("#FFFFFF");

    // Constructor enforces valid creation
    public Note(Guid userId, string title, string content)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("UserId is required");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");

        UserId = userId;
        Title = title;
        Content = content;
    }

    // ----------------------------
    // DOMAIN BEHAVIOR METHODS
    // ----------------------------

    public void Update(string title, string content)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty");

        Title = title;
        Content = content;

        MarkUpdated();
    }

    public void Archive()
    {
        if (Status == NoteStatus.Trashed)
            throw new InvalidOperationException("Cannot archive a trashed note");

        Status = NoteStatus.Archived;
        MarkUpdated();
    }

    public void UnArchive()
    {
        if (Status != NoteStatus.Archived)
            throw new InvalidOperationException("Note is not archived");

        Status = NoteStatus.Active;
        MarkUpdated();
    }

    public void Trash()
    {
        Status = NoteStatus.Trashed;
        MarkUpdated();
    }

    public void Restore()
    {
        if (Status != NoteStatus.Trashed)
            throw new InvalidOperationException("Note is not trashed");

        Status = NoteStatus.Active;
        MarkUpdated();
    }

    public void TogglePin()
    {
        // Optional rule: cannot pin trashed notes
        if (Status == NoteStatus.Trashed)
            throw new InvalidOperationException("Cannot pin a trashed note");

        IsPinned = !IsPinned;
        MarkUpdated();
    }

    public void ChangeColor(string color)
    {
        Color = NoteColor.Create(color);
        MarkUpdated();
    }
}