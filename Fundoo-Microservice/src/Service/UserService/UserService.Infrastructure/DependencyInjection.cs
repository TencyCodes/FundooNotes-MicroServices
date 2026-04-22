using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using System.Text;
using UserService.Application.Interfaces;
using UserService.Infrastructure.Configurations;
using UserService.Infrastructure.Persistence;
using UserService.Infrastructure.Repositories;
using UserService.Infrastructure.Services;

namespace UserService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ConfigureMongoGuidSerialization();

        // binding mongo setting from appsettings.json
        services.Configure<MongoDbSettings>(
            configuration.GetSection("MongoDbSettings"));

        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection("JwtSettings"))
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.Secret), "JWT secret is required.")
            .Validate(settings => Encoding.UTF8.GetByteCount(settings.Secret) >= 16, "JWT secret must be at least 128 bits (16 bytes).")
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.Issuer), "JWT issuer is required.")
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.Audience), "JWT audience is required.")
            .Validate(settings => settings.ExpiryInHours > 0, "JWT expiry must be greater than zero.")
            .ValidateOnStart();

        // Register MongoDbContext
        services.AddSingleton<MongoDbContext>();

        // Register repositories
        services.AddScoped<IUserRepository, UserRepository>();

        // Register JWT service
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }

    private static void ConfigureMongoGuidSerialization()
    {
        BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        BsonSerializer.TryRegisterSerializer(new NullableSerializer<Guid>(new GuidSerializer(GuidRepresentation.Standard)));
    }
}

