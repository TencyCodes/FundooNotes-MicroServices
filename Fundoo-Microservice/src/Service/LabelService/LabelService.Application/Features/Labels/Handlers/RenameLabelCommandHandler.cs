using MediatR;
using LabelService.Application.Features.Labels.Commands;
using LabelService.Application.Interfaces;

namespace LabelService.Application.Features.Labels.Handlers;

public class RenameLabelCommandHandler
    : IRequestHandler<RenameLabelCommand, Unit>
{
    private readonly ILabelRepository _repo;

    public RenameLabelCommandHandler(ILabelRepository repo)
    {
        _repo = repo;
    }

    public async Task<Unit> Handle(RenameLabelCommand request, CancellationToken ct)
    {
        var label = await _repo.GetByIdAsync(request.Dto.LabelId)
            ?? throw new Exception("Label not found");

        // Ownership validation (VERY IMPORTANT)
        if (label.UserId != request.UserId)
            throw new UnauthorizedAccessException("Access denied");

        label.Rename(request.Dto.NewName);

        await _repo.UpdateAsync(label);

        return Unit.Value;
    }
}