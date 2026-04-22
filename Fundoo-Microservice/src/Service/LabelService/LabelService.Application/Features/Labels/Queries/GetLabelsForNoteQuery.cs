using MediatR;
using LabelService.Application.DTOs;

namespace LabelService.Application.Features.Labels.Queries;

public record GetLabelsForNoteQuery(Guid UserId, Guid NoteId)
    : IRequest<List<LabelResponseDto>>;