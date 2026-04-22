using CollaborationService.Application.Interfaces;
using CollaborationService.Infrastructure.Configurations;
using CollaborationService.Infrastructure.Persistence;
using CollaborationService.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CollaborationService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDbSettings"));

        services.AddSingleton<MongoDbContext>();

        services.AddScoped<ICollaborationRepository, CollaborationRepository>();

        return services;
    }
}
