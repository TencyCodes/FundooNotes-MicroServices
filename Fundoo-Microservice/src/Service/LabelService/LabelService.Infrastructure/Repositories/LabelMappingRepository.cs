using MongoDB.Driver;
using LabelService.Application.Interfaces;
using LabelService.Domain.Entities;
using LabelService.Infrastructure.Persistence;

namespace LabelService.Infrastructure.Repositories;

public class LabelMappingRepository : ILabelMappingRepository
{
    private readonly IMongoCollection<NoteLabelMapping> _mappings;

    public LabelMappingRepository(MongoDbContext context)
    {
        _mappings = context.Mappings;
    }

    public async Task AddAsync(NoteLabelMapping mapping)
    {
        // Create mapping between note and label
        await _mappings.InsertOneAsync(mapping);
    }

    public async Task<List<NoteLabelMapping>> GetByNoteIdAsync(Guid noteId)
    {
        // Fetch all labels linked to a note
        return await _mappings
            .Find(m => m.NoteId == noteId)
            .ToListAsync();
    }

    public async Task RemoveAsync(Guid noteId, Guid labelId)
    {
        // Remove specific mapping
        await _mappings.DeleteOneAsync(
            m => m.NoteId == noteId && m.LabelId == labelId
        );
    }
}