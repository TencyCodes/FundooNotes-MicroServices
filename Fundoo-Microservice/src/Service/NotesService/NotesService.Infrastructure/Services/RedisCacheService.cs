using NotesService.Application.Interfaces;
using StackExchange.Redis;

namespace NotesService.Infrastructure.Services;

public class RedisCacheService : ICacheService
{
    private readonly IDatabase _db;

    public RedisCacheService(IConnectionMultiplexer redis)
    {
        // Multiplexer manages connections efficiently (singleton)
        // Avoid creating connections per request (performance issue)
        _db = redis.GetDatabase();
    }

    public async Task<string?> GetAsync(string key)
    {
        // Fetch cached value
        // Returns null if key not found
        return await _db.StringGetAsync(key);
    }

    public async Task SetAsync(string key, string value, TimeSpan expiry)
    {
        // Store value with expiration
        // Expiry prevents stale data accumulation
        await _db.StringSetAsync(key, value, expiry);
    }

    public async Task RemoveAsync(string key)
    {
        // Invalidate cache explicitly
        // Critical after write operations
        await _db.KeyDeleteAsync(key);
    }
}