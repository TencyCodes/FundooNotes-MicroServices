using MongoDB.Driver;
using NotesService.Domain.Entities;
using NotesService.Infrastructure.Configurations;
using Microsoft.Extensions.Options;

namespace NotesService.Infrastructure.Persistence;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        // Create Mongo client using connection string
        // This manages connection pooling internally
        var client = new MongoClient(settings.Value.ConnectionString);

        // Select database (creates if not exists)
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    // Expose Notes collection
    // Centralized access prevents duplication across repositories
    public IMongoCollection<Note> Notes =>
        _database.GetCollection<Note>("Notes");
}