namespace CollaborationService.Application.DTOs;

// Input to share note with another user
public record AddCollaboratorDto(
    Guid NoteId,
    Guid CollaboratorUserId
);
