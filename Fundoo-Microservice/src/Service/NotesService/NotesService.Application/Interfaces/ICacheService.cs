namespace NotesService.Application.Interfaces;

// Abstraction over Redis
public interface ICacheService
{
    Task<string?> GetAsync(string key);

    Task SetAsync(string key, string value, TimeSpan expiry);

    Task RemoveAsync(string key);
}