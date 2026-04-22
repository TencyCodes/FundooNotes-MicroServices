using MongoDB.Driver;
using LabelService.Domain.Entities;
using LabelService.Infrastructure.Configurations;
using Microsoft.Extensions.Options;

namespace LabelService.Infrastructure.Persistence;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        // MongoClient is thread-safe → safe to reuse across app
        var client = new MongoClient(settings.Value.ConnectionString);

        // Select DB (created automatically if not exists)
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    // -------------------------------
    // Collections
    // -------------------------------

    public IMongoCollection<Label> Labels =>
        _database.GetCollection<Label>("Labels");

    public IMongoCollection<NoteLabelMapping> Mappings =>
        _database.GetCollection<NoteLabelMapping>("NoteLabelMappings");
}