using EcoAI.Knowledge.Infrastrucre.Persistence;
using EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EcoAI.Knowledge.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddKnowledgeInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<KnowledgeDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("ecoai")));

        services.AddScoped<IKnowledgeDocumentRepository, KnowledgeDocumentRepository>();

        return services;
    }
}