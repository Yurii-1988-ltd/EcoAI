

using EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada;
using EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada.Models;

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
            options.UseSqlServer(configuration.GetConnectionString("sql")));

        // Repositories
        services.AddScoped<IKnowledgeDocumentRepository, KnowledgeDocumentRepository>();
        services.AddScoped<IKnowledgeSourceRepository, KnowledgeSourceRepository>();
        services.AddScoped<IKnowledgeUnitOfWork, KnowledgeUnitOfWork>();

        // Connectors
        services.AddHttpClient<ZakonRadaConnector>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);

            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "EcoAI/1.0 (Knowledge Document Collector)");
        });
        services.AddHttpClient<ZakonRadaCatalogClient>(client =>
        {
            client.Timeout = TimeSpan.FromMinutes(2);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "EcoAI/1.0 (Knowledge Document Collector)");
        });

        services.AddTransient<IKnowledgeSourceConnector>(sp =>
            sp.GetRequiredService<ZakonRadaConnector>());

        services.AddScoped<IKnowledgeSourceConnectorResolver,
            KnowledgeSourceConnectorResolver>();
        services.AddTransient<ZakonRadaCatalogParser>();
        services.AddTransient<IZakonRadaCatalogService, ZakonRadaCatalogService>();


        return services;
    }

    public static IServiceCollection AddKnowledgeApplication(
        this IServiceCollection services)
    {

        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(CreateKnowledgeSourceCommandHandler).Assembly));

        return services;
    }
}