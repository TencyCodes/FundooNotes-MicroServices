using NotesService.Domain.Entities;

namespace NotesService.Application.Interfaces;

public interface INoteRepository
{
    Task CreateAsync(Note note);

    Task<Note?> GetByIdAsync(Guid id);

    Task<List<Note>> GetByUserIdAsync(Guid userId);

    Task UpdateAsync(Note note);
}