namespace NotesService.Infrastructure.Configurations;

// Strongly typed Redis configuration
// Avoids hardcoding connection strings in code
public class RedisSettings
{
    public string ConnectionString { get; set; } = string.Empty;
}