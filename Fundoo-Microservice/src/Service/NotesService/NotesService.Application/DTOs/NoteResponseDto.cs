namespace NotesService.Application.DTOs;

public record NoteResponseDto(
    Guid Id,
    string Title,
    string Content,
    string Status,
    bool IsPinned,
    string Color
);