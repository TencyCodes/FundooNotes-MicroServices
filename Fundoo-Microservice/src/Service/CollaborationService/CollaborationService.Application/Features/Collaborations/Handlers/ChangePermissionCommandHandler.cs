using CollaborationService.Application.Features.Collaborations.Commands;
using CollaborationService.Application.Interfaces;
using MediatR;

namespace CollaborationService.Application.Features.Collaborations.Handlers;

public class ChangePermissionCommandHandler : IRequestHandler<ChangePermissionCommand, Unit>
{
    private readonly ICollaborationRepository _repo;

    public ChangePermissionCommandHandler(ICollaborationRepository repo)
    {
        _repo = repo;
    }

    public async Task<Unit> Handle(ChangePermissionCommand request, CancellationToken ct)
    {
        var dto = request.Dto;

        var collaboration = await _repo.GetAsync(dto.NoteId, dto.CollaboratorUserId)
            ?? throw new Exception("Collaboration not found");

        if (collaboration.OwnerUserId != request.OwnerUserId)
            throw new UnauthorizedAccessException("Only owner can change permissions");

        collaboration.ChangePermission(dto.Permission);

        return Unit.Value;
    }
}
