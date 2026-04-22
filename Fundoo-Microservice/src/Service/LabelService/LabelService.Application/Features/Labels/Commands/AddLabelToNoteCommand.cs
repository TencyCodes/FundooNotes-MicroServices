using MediatR;
using LabelService.Application.DTOs;

namespace LabelService.Application.Features.Labels.Commands;

public record AddLabelToNoteCommand(Guid UserId, AddLabelToNoteDto Dto)
    : IRequest<Unit>;