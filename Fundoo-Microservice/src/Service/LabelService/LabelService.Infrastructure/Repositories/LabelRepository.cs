using MongoDB.Driver;
using LabelService.Application.Interfaces;
using LabelService.Domain.Entities;
using LabelService.Infrastructure.Persistence;

namespace LabelService.Infrastructure.Repositories;

public class LabelRepository : ILabelRepository
{
    private readonly IMongoCollection<Label> _labels;

    public LabelRepository(MongoDbContext context)
    {
        // Use centralized context instead of creating client here
        _labels = context.Labels;
    }

    public async Task CreateAsync(Label label)
    {
        // Inserts new label document
        await _labels.InsertOneAsync(label);
    }

    public async Task<Label?> GetByIdAsync(Guid id)
    {
        // Fetch label by Id
        return await _labels
            .Find(l => l.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Label>> GetByUserIdAsync(Guid userId)
    {
        // Multi-tenant isolation → only user's labels
        return await _labels
            .Find(l => l.UserId == userId)
            .ToListAsync();
    }

    public async Task<Label?> GetByNameAsync(Guid userId, string name)
    {
        // Prevent duplicate label per user
        return await _labels
            .Find(l => l.UserId == userId && l.Name.Value == name)
            .FirstOrDefaultAsync();
    }

    public async Task UpdateAsync(Label label)
    {
        // Replace full document (safe for aggregate root)
        await _labels.ReplaceOneAsync(
            l => l.Id == label.Id,
            label
        );
    }
}