
using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Infrastrucre.Connectors.Html;
using EcoAI.Knowledge.Infrastrucre.Extraction;
using EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;
using EcoAI.Knowledge.Infrastructure.Extraction.Parsers;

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

        // Zakon.Rada connector
        services.AddHttpClient<ZakonRadaConnector>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "EcoAI/1.0 (Knowledge Document Collector)");
        });

        // Universal document downloader
        services.AddHttpClient<KnowledgeDocumentDownloader>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "EcoAI/1.0 (Knowledge Document Collector)");
        });

        services.AddTransient<IKnowledgeDocumentDownloader>(sp =>
            sp.GetRequiredService<KnowledgeDocumentDownloader>());

        // Zakon.Rada catalog
        services.AddHttpClient<ZakonRadaCatalogClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "EcoAI/1.0 (Knowledge Document Collector)");
        });

        // WHO
        services.AddHttpClient<WhoConnector>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "EcoAI/1.0 (Knowledge Document Collector)");
        });

        // EUR-Lex
        services.AddHttpClient<EurLexConnector>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "EcoAI/1.0 (Knowledge Document Collector)");
        });

        // Source connectors
        services.AddTransient<IKnowledgeSourceConnector>(sp =>
            sp.GetRequiredService<ZakonRadaConnector>());

        services.AddTransient<IKnowledgeSourceConnector>(sp =>
            sp.GetRequiredService<EurLexConnector>());

        services.AddTransient<IKnowledgeSourceConnector>(sp =>
            sp.GetRequiredService<WhoConnector>());

        services.AddScoped<IKnowledgeSourceConnectorResolver,
            KnowledgeSourceConnectorResolver>();
        services.AddScoped<
    ISamplingPointRequirementExtractor,
    SamplingPointRequirementExtractor>();

        // Document processing
        services.AddTransient<ZakonRadaCatalogParser>();
        services.AddTransient<IZakonRadaCatalogService, ZakonRadaCatalogService>();
        services.AddTransient<IPdfTextExtractor, PdfTextExtractor>();
        services.AddScoped<IOcrTextExtractor, TesseractOcrTextExtractor>();
        services.AddTransient<ITextNormalizer, TextNormalizer>();
        services.AddTransient<IHtmlTextExtractor, HtmlTextExtractor>();
        services.AddScoped<EurLexAirQualityParser>();
        services.AddScoped<IRegulatoryDataExtractor, RegulatoryDataExtractor>();
        services.AddScoped<IAverageExposureSamplingPointsExtractor, AverageExposureSamplingPointsExtractor>();
        services.AddScoped<EurLexCriticalLevelsParser>();
        services.AddScoped<EurLexExposureParser>();
        services.AddScoped<EurLexAssessmentThresholdsParser>();
        services.AddScoped<EurLexThresholdsParser>();
        services.AddScoped<EurLexSamplingPointsParser>();
        // Sampling point rules
        services.AddScoped<EurLexSamplingPointRulesParser>();
        services.AddScoped<ISamplingPointRuleExtractor, SamplingPointRuleExtractor>();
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
