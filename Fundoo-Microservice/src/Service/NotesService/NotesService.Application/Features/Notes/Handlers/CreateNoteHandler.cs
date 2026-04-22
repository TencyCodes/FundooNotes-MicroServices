using MediatR;
using NotesService.Application.Features.Notes.Commands;
using NotesService.Application.Interfaces;
using NotesService.Domain.Entities;

namespace NotesService.Application.Features.Notes.Handlers;

public class CreateNoteCommandHandler
    : IRequestHandler<CreateNoteCommand, Guid>
{
    private readonly INoteRepository _repo;
    private readonly ICacheService _cache;

    public CreateNoteCommandHandler(
        INoteRepository repo,
        ICacheService cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public async Task<Guid> Handle(CreateNoteCommand request, CancellationToken ct)
    {
        var dto = request.Dto;

        // Create domain entity (business rules enforced here)
        var note = new Note(
            request.UserId,
            dto.Title,
            dto.Content
        );

        if (!string.IsNullOrEmpty(dto.Color))
            note.ChangeColor(dto.Color);

        await _repo.CreateAsync(note);

        // Invalidate cache (important for consistency)
        var cacheKey = $"notes:user:{request.UserId}";
        await _cache.RemoveAsync(cacheKey);

        return note.Id;
    }
}