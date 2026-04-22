using MediatR;
using LabelService.Application.DTOs;

namespace LabelService.Application.Features.Labels.Queries;

public record GetLabelQuery(Guid UserId): IRequest<List<LabelResponseDto>>;
