using MongoDB.Driver;
using NotesService.Application.Interfaces;
using NotesService.Domain.Entities;
using NotesService.Infrastructure.Persistence;

namespace NotesService.Infrastructure.Repositories;

public class NoteRepository : INoteRepository
{
    private readonly IMongoCollection<Note> _notes;

    public NoteRepository(MongoDbContext context)
    {
        // Inject Mongo context instead of creating client here
        // Keeps connection management centralized
        _notes = context.Notes;
    }

    public async Task CreateAsync(Note note)
    {
        // Inserts new document into Mongo collection
        // Mongo handles schema dynamically
        await _notes.InsertOneAsync(note);
    }

    public async Task<Note?> GetByIdAsync(Guid id)
    {
        // Efficient filter query using indexed Id
        return await _notes
            .Find(n => n.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Note>> GetByUserIdAsync(Guid userId)
    {
        // Query notes belonging to specific user
        // Critical for multi-tenant isolation
        return await _notes
            .Find(n => n.UserId == userId)
            .ToListAsync();
    }

    public async Task UpdateAsync(Note note)
    {
        // Replace entire document (safe because entity is aggregate root)
        // Ensures consistency of full object
        await _notes.ReplaceOneAsync(n => n.Id == note.Id, note);
    }
}