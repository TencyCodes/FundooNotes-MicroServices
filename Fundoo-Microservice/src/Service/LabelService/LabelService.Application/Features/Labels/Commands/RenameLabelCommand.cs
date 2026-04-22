using MediatR;
using LabelService.Application.DTOs;

namespace LabelService.Application.Features.Labels.Commands;

public record RenameLabelCommand(Guid UserId, RenameLabelDto Dto)
    : IRequest<Unit>;