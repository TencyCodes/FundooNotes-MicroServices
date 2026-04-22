using MediatR;
using NotesService.Application.DTOs;

namespace NotesService.Application.Features.Notes.Commands;

// Command returns NoteId
public record CreateNoteCommand(
    Guid UserId, // extracted from JWT later
    CreateNoteDto Dto
) : IRequest<Guid>;