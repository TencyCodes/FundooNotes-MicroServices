using CollaborationService.Application.DTOs;
using CollaborationService.Application.Features.Collaborations.Queries;
using CollaborationService.Application.Interfaces;
using MediatR;

namespace CollaborationService.Application.Features.Collaborations.Handlers;

public class GetCollaboratorsQueryHandler : IRequestHandler<GetCollaboratorsQuery, List<CollaboratorResponseDto>>
{
    private readonly ICollaborationRepository _repo;

    public GetCollaboratorsQueryHandler(ICollaborationRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<CollaboratorResponseDto>> Handle(GetCollaboratorsQuery request, CancellationToken cancellationToken)
    {
        var collaborations = await _repo.GetByNoteIdAsync(request.NoteId);

        return collaborations
            .Select(c => new CollaboratorResponseDto(c.CollaboratorUserId, c.Permission))
            .ToList();
    }
}
