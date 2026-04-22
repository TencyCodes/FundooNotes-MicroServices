using MediatR;
using NotesService.Application.DTOs;

namespace NotesService.Application.Features.Notes.Queries;

public record GetUserNotesQuery(Guid UserId)
    : IRequest<List<NoteResponseDto>>;