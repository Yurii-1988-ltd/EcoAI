
namespace EcoAI.Knowledge.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddKnowledgeModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddKnowledgeInfrastructure(configuration);
        services.AddKnowledgeApplication();

        return services;
    }

    public static IServiceCollection AddKnowledgeInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<KnowledgeDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("ecoai")));

        services.AddScoped<IKnowledgeDocumentRepository, KnowledgeDocumentRepository>();
        services.AddScoped<IKnowledgeSourceRepository, KnowledgeSourceRepository>();
        services.AddScoped<IKnowledgeUnitOfWork, KnowledgeUnitOfWork>();

        return services;
    }

    public static IServiceCollection AddKnowledgeApplication(
        this IServiceCollection services)
    {
        services.AddScoped<IKnowledgeSourceService, KnowledgeSourceService>();

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(CreateKnowledgeSourceCommandHandler).Assembly));

        return services;
    }
}