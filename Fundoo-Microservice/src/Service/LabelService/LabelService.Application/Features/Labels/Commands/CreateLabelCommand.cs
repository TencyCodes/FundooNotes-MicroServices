using MediatR;
using LabelService.Application.DTOs;

namespace LabelService.Application.Features.Labels.Commands;

public record CreateLabelCommand(Guid UserId, CreateLabelDto Dto)
    : IRequest<Guid>;