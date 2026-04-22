using CollaborationService.Application.Features.Collaborations.Commands;
using CollaborationService.Application.Interfaces;
using CollaborationService.Domain.Entities;
using MediatR;

namespace CollaborationService.Application.Features.Collaborations.Handlers;

public class AddCollaboratorCommandHandler : IRequestHandler<AddCollaboratorCommand, Unit>
{
    private readonly ICollaborationRepository _repo;

    public AddCollaboratorCommandHandler(ICollaborationRepository repo)
    {
        _repo = repo;
    }

    public async Task<Unit> Handle(AddCollaboratorCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var existing = await _repo.GetAsync(dto.NoteId, dto.CollaboratorUserId);

        if (existing != null)
            throw new Exception("Collaborator already added");

        var collaboration = new Collaboration(
            dto.NoteId,
            request.OwnerUserId,
            dto.CollaboratorUserId);

        await _repo.AddAsync(collaboration);

        return Unit.Value;
    }
}
