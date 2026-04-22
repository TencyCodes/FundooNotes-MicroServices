using CollaborationService.Domain.Enums;

namespace CollaborationService.Application.DTOs;

public record ChangePermissionDto(
    Guid NoteId,
    Guid CollaboratorUserId,
    Permission Permission
);
