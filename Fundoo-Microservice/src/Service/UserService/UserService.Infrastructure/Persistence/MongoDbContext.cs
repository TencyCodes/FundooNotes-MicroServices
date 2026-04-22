using MongoDB.Driver;
using UserService.Domain.Entities;
using UserService.Infrastructure.Configurations;
using Microsoft.Extensions.Options;

namespace UserService.Infrastructure.Persistence;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        //Create Mongo Client using connection string
        var client  = new MongoClient(settings.Value.ConnectionString);

        //Select database
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }
    //This exposes Users Collection 
    public IMongoCollection<User> Users => _database.GetCollection<User>("Users");
}