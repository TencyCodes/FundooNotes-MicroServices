using CollaborationService.Application.Features.Collaborations.Commands;
using CollaborationService.Application.Interfaces;
using MediatR;

namespace CollaborationService.Application.Features.Collaborations.Handlers;

public class RemoveCollaboratorCommandHandler : IRequestHandler<RemoveCollaboratorCommand, Unit>
{
    private readonly ICollaborationRepository _repo;

    public RemoveCollaboratorCommandHandler(ICollaborationRepository repo)
    {
        _repo = repo;
    }

    public async Task<Unit> Handle(RemoveCollaboratorCommand request, CancellationToken cancellationToken)
    {
        await _repo.RemoveAsync(request.Dto.NoteId, request.Dto.CollaboratorUserId);

        return Unit.Value;
    }
}
