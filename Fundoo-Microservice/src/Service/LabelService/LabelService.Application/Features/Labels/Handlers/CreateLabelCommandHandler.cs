using MediatR;
using LabelService.Application.Features.Labels.Commands;
using LabelService.Application.Interfaces;
using LabelService.Domain.Entities;

namespace LabelService.Application.Features.Labels.Handlers;

public class CreateLabelCommandHandler
    : IRequestHandler<CreateLabelCommand, Guid>
{
    private readonly ILabelRepository _repo;

    public CreateLabelCommandHandler(ILabelRepository repo)
    {
        _repo = repo;
    }

    public async Task<Guid> Handle(CreateLabelCommand request, CancellationToken ct)
    {
        // Check duplicate label per user (CRITICAL RULE)
        var existing = await _repo.GetByNameAsync(request.UserId, request.Dto.Name);

        if (existing != null)
            throw new Exception("Label already exists");

        var label = new Label(request.UserId, request.Dto.Name);

        await _repo.CreateAsync(label);

        return label.Id;
    }
}