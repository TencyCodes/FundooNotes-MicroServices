using MediatR;
using NotesService.Application.DTOs;

namespace NotesService.Application.Features.Notes.Commands;

public record UpdateNoteCommand(
    Guid UserId,
    UpdateNoteDto Dto
) : IRequest<Unit>;