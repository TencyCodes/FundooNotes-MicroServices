namespace NotesService.Domain.Enums;

// Instead of multiple booleans → we control lifecycle cleanly
public enum NoteStatus
{
    Active = 0,
    Archived = 1,
    Trashed = 2
}