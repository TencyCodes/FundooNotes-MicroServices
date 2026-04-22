using MediatR;
using LabelService.Application.Features.Labels.Commands;
using LabelService.Application.Interfaces;
using LabelService.Domain.Entities;

namespace LabelService.Application.Features.Labels.Handlers;

public class AddLabelToNoteCommandHandler
    : IRequestHandler<AddLabelToNoteCommand, Unit>
{
    private readonly ILabelRepository _labelRepo;
    private readonly ILabelMappingRepository _mappingRepo;

    public AddLabelToNoteCommandHandler(
        ILabelRepository labelRepo,
        ILabelMappingRepository mappingRepo)
    {
        _labelRepo = labelRepo;
        _mappingRepo = mappingRepo;
    }

    public async Task<Unit> Handle(AddLabelToNoteCommand request, CancellationToken ct)
    {
        var dto = request.Dto;

        var label = await _labelRepo.GetByIdAsync(dto.LabelId)
            ?? throw new Exception("Label not found");

        // Ownership validation
        if (label.UserId != request.UserId)
            throw new UnauthorizedAccessException("Cannot use another user's label");

        // Create mapping
        var mapping = new NoteLabelMapping(
            dto.NoteId,
            dto.LabelId,
            request.UserId
        );

        await _mappingRepo.AddAsync(mapping);

        return Unit.Value;
    }
}