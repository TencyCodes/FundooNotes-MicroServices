namespace NotesService.Infrastructure.Configurations;

// Maps Mongo config from appsettings.json
// Keeps connection details centralized and environment-friendly
public class MongoDbSettings
{
    public string ConnectionString { get; set; } = string.Empty; // Mongo server URL
    public string DatabaseName { get; set; } = string.Empty;     // DB name
    public string NotesCollectionName { get; set; } = "Notes";   // Collection name
}