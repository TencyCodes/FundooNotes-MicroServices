using CollaborationService.Application.DTOs;
using MediatR;

namespace CollaborationService.Application.Features.Collaborations.Commands;

public record RemoveCollaboratorCommand(Guid OwnerUserId, RemoveCollaboratorDto Dto) : IRequest<Unit>;
