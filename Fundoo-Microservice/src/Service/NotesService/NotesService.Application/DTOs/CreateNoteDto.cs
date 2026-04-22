namespace NotesService.Application.DTOs;

// DTO used when creating a note
public record CreateNoteDto(
    string Title,
    string Content,
    string? Color
);