using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using LabelService.Application.Interfaces;
using LabelService.Infrastructure.Configurations;
using LabelService.Infrastructure.Persistence;
using LabelService.Infrastructure.Repositories;

namespace LabelService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // -------------------------------
        // Mongo Configuration
        // -------------------------------
        services.Configure<MongoDbSettings>(
            configuration.GetSection("MongoDbSettings"));

        services.AddSingleton<MongoDbContext>();
        // Singleton → MongoClient internally handles pooling

        // -------------------------------
        // Repositories
        // -------------------------------
        services.AddScoped<ILabelRepository, LabelRepository>();
        services.AddScoped<ILabelMappingRepository, LabelMappingRepository>();

        return services;
    }
}