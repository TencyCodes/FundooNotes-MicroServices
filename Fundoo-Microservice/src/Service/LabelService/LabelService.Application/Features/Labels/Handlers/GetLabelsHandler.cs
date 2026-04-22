using MediatR;
using LabelService.Application.DTOs;
using LabelService.Application.Features.Labels.Queries;
using LabelService.Application.Interfaces;

namespace LabelService.Application.Features.Labels.Handlers;

public class GetLabelsQueryHandler
    : IRequestHandler<GetLabelQuery, List<LabelResponseDto>>
{
    private readonly ILabelRepository _repo;

    public GetLabelsQueryHandler(ILabelRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<LabelResponseDto>> Handle(GetLabelQuery request, CancellationToken ct)
    {
        var labels = await _repo.GetByUserIdAsync(request.UserId);

        return labels.Select(l => new LabelResponseDto(
            l.Id,
            l.Name.Value
        )).ToList();
    }
}