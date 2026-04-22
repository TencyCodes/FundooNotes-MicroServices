using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NotesService.Application.Interfaces;
using NotesService.Infrastructure.Configurations;
using NotesService.Infrastructure.Persistence;
using NotesService.Infrastructure.Repositories;
using NotesService.Infrastructure.Services;
using StackExchange.Redis;

namespace NotesService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // -------------------------------
        // MongoDB Configuration
        // -------------------------------
        services.Configure<MongoDbSettings>(
            configuration.GetSection("MongoDbSettings"));

        services.AddSingleton<MongoDbContext>();
        // Singleton is fine because Mongo client is thread-safe

        // -------------------------------
        // Redis Configuration
        // -------------------------------
        services.Configure<RedisSettings>(
            configuration.GetSection("RedisSettings"));

        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var config = sp.GetRequiredService<IConfiguration>();

            // Create single Redis connection (recommended)
            return ConnectionMultiplexer.Connect(
                config.GetSection("RedisSettings:ConnectionString").Value);
        });

        // -------------------------------
        // Repository + Services
        // -------------------------------
        services.AddScoped<INoteRepository, NoteRepository>();
        services.AddScoped<ICacheService, RedisCacheService>();

        return services;
    }
}