using CollaborationService.Domain.Enums;

namespace CollaborationService.Application.DTOs;

public record CollaboratorResponseDto(
    Guid CollaboratorUserId,
    Permission Permission
);
