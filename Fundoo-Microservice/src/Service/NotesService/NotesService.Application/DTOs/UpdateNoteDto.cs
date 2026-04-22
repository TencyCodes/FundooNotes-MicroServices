namespace NotesService.Application.DTOs;

public record UpdateNoteDto(
    Guid NoteId,
    string Title,
    string Content
);