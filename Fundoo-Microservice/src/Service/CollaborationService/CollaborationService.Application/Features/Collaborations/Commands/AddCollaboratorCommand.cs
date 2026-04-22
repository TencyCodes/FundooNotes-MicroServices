using CollaborationService.Application.DTOs;
using MediatR;

namespace CollaborationService.Application.Features.Collaborations.Commands;

public record AddCollaboratorCommand(Guid OwnerUserId, AddCollaboratorDto Dto) : IRequest<Unit>;
