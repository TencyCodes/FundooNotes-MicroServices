using MediatR;
using NotesService.Application.DTOs;
using NotesService.Application.Features.Notes.Queries;
using NotesService.Application.Interfaces;
using System.Text.Json;

namespace NotesService.Application.Features.Notes.Handlers;

public class GetUserNotesQueryHandler
    : IRequestHandler<GetUserNotesQuery, List<NoteResponseDto>>
{
    private readonly INoteRepository _repo;
    private readonly ICacheService _cache;

    public GetUserNotesQueryHandler(
        INoteRepository repo,
        ICacheService cache)
    {
        _repo = repo;
        _cache = cache;
    }

    public async Task<List<NoteResponseDto>> Handle(GetUserNotesQuery request, CancellationToken ct)
    {
        var cacheKey = $"notes:user:{request.UserId}";

        // 1. Try cache first
        var cached = await _cache.GetAsync(cacheKey);

        if (cached != null)
        {
            return JsonSerializer.Deserialize<List<NoteResponseDto>>(cached)!;
        }

        // 2. Fetch from DB
        var notes = await _repo.GetByUserIdAsync(request.UserId);

        var result = notes.Select(n => new NoteResponseDto(
            n.Id,
            n.Title,
            n.Content,
            n.Status.ToString(),
            n.IsPinned,
            n.Color.Value
        )).ToList();

        // 3. Store in cache
        await _cache.SetAsync(
            cacheKey,
            JsonSerializer.Serialize(result),
            TimeSpan.FromMinutes(5)
        );

        return result;
    }
}