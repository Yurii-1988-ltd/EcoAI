
using EcoAI.Knowledge.Infrastrucre.Connectors.Ocr;
using EcoAI.Knowledge.Infrastrucre.Connectors.Text;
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
        // Persistence
        services.AddDbContext<KnowledgeDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("sql")));

        // Repositories
        services.AddScoped<IKnowledgeDocumentRepository, KnowledgeDocumentRepository>();
        services.AddScoped<IKnowledgeSourceRepository, KnowledgeSourceRepository>();
        services.AddScoped<IKnowledgeUnitOfWork, KnowledgeUnitOfWork>();

        // Zakon.Rada HTTP clients
        services.AddHttpClient<ZakonRadaConnector>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "EcoAI/1.0 (Knowledge Document Collector)");
        });

        services.AddHttpClient<IZakonRadaDocumentDownloader, ZakonRadaDocumentClient>(
            client =>
            {
                client.Timeout = TimeSpan.FromSeconds(60);
                client.DefaultRequestHeaders.UserAgent.ParseAdd(
                    "EcoAI/1.0 (Knowledge Document Collector)");
            });
        services.AddHttpClient<ZakonRadaCatalogClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "EcoAI/1.0 (Knowledge Document Collector)");
        });

        // Connectors
        services.AddTransient<IKnowledgeSourceConnector>(sp =>
            sp.GetRequiredService<ZakonRadaConnector>());

        services.AddTransient<IZakonRadaDocumentDownloader>(sp =>
            sp.GetRequiredService<ZakonRadaDocumentClient>());

        services.AddScoped<IKnowledgeSourceConnectorResolver,
            KnowledgeSourceConnectorResolver>();

        // Document processing
        services.AddTransient<ZakonRadaCatalogParser>();
        services.AddTransient<IZakonRadaCatalogService, ZakonRadaCatalogService>();
        services.AddTransient<IPdfTextExtractor, PdfTextExtractor>();
        services.AddScoped<IOcrTextExtractor, TesseractOcrTextExtractor>();
        services.AddTransient<ITextNormalizer, TextNormalizer>();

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
