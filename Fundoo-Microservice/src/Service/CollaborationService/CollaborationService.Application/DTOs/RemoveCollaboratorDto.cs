namespace CollaborationService.Application.DTOs;

public record RemoveCollaboratorDto(
    Guid NoteId,
    Guid CollaboratorUserId
);
