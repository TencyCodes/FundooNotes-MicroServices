using CollaborationService.Application.DTOs;
using MediatR;

namespace CollaborationService.Application.Features.Collaborations.Queries;

public record GetCollaboratorsQuery(Guid NoteId) : IRequest<List<CollaboratorResponseDto>>;
