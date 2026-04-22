using CollaborationService.Application.Interfaces;
using CollaborationService.Domain.Entities;
using CollaborationService.Infrastructure.Persistence;
using MongoDB.Driver;

namespace CollaborationService.Infrastructure.Repositories;

public class CollaborationRepository : ICollaborationRepository
{
    private readonly IMongoCollection<Collaboration> _collection;

    public CollaborationRepository(MongoDbContext context)
    {
        _collection = context.Collaborations;
    }

    public async Task AddAsync(Collaboration collaboration)
    {
        await _collection.InsertOneAsync(collaboration);
    }

    public async Task RemoveAsync(Guid noteId, Guid collaboratorUserId)
    {
        await _collection.DeleteOneAsync(
            c => c.NoteId == noteId &&
                 c.CollaboratorUserId == collaboratorUserId);
    }

    public async Task<Collaboration?> GetAsync(Guid noteId, Guid collaboratorUserId)
    {
        return await _collection
            .Find(c => c.NoteId == noteId &&
                       c.CollaboratorUserId == collaboratorUserId)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Collaboration>> GetByNoteIdAsync(Guid noteId)
    {
        return await _collection
            .Find(c => c.NoteId == noteId)
            .ToListAsync();
    }
}
