using EcoAI.Knowledge.Infrastrucre.Extraction.LegalRequirements;
using EcoAI.Knowledge.Infrastructure.Persistence;

namespace EcoAI.Knowledge.Infrastructure;

/// <summary>
/// Registers Knowledge module dependencies.
/// </summary>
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
        services.AddScoped<IRegulatoryStandardRepository, RegulatoryStandardRepository>();
        services.AddScoped<ISamplingPointRequirementRepository, SamplingPointRequirementRepository>();
        services.AddScoped<ISamplingPointRuleRepository, SamplingPointRuleRepository>();
        services.AddScoped<IUltrafineParticleSamplingPointRequirementRepository, UltrafineParticleSamplingPointRequirementRepository>();
        services.AddScoped<IAverageExposureSamplingPointRequirementRepository, AverageExposureSamplingPointRequirementRepository>();
        services.AddScoped<ICriticalLevelSamplingPointRequirementRepository, CriticalLevelSamplingPointRequirementRepository>();
        services.AddScoped<ILegalRequirementRepository, LegalRequirementRepository>();
       
        services.AddScoped<IKnowledgeUnitOfWork, KnowledgeUnitOfWork>();

        // Annex III - Section D: ultrafine particle sampling points
        services.AddScoped<EurLexUltrafineParticleSamplingPointsParser>();

        services.AddScoped<
            IUltrafineParticleSamplingPointsExtractor,
            UltrafineParticleSamplingPointsExtractor>();

        // HTTP clients
        RegisterHttpClients(services);

        // Source connectors
        RegisterSourceConnectors(services);

        // Document processing
        RegisterDocumentProcessing(services);

        // Regulatory data extraction
        RegisterRegulatoryDataExtraction(services);

        return services;
    }

    private static void RegisterHttpClients(IServiceCollection services)
    {
        // Zakon.Rada
        services.AddHttpClient<ZakonRadaConnector>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "EcoAI/1.0 (Knowledge Document Collector)");
        });

        services.AddHttpClient<ZakonRadaCatalogClient>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(60);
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
    }

    private static void RegisterSourceConnectors(IServiceCollection services)
    {
        services.AddTransient<IKnowledgeSourceConnector>(sp =>
            sp.GetRequiredService<ZakonRadaConnector>());

        services.AddTransient<IKnowledgeSourceConnector>(sp =>
            sp.GetRequiredService<EurLexConnector>());

        services.AddTransient<IKnowledgeSourceConnector>(sp =>
            sp.GetRequiredService<WhoConnector>());

        services.AddScoped<IKnowledgeSourceConnectorResolver,
            KnowledgeSourceConnectorResolver>();
    }

    private static void RegisterDocumentProcessing(IServiceCollection services)
    {
        // Catalog
        services.AddTransient<ZakonRadaCatalogParser>();
        services.AddTransient<IZakonRadaCatalogService, ZakonRadaCatalogService>();

        // Text extraction
        services.AddTransient<IPdfTextExtractor, PdfTextExtractor>();
        services.AddScoped<IOcrTextExtractor, TesseractOcrTextExtractor>();
        services.AddTransient<ITextNormalizer, TextNormalizer>();
        services.AddTransient<IHtmlTextExtractor, HtmlTextExtractor>();
    }

    private static void RegisterRegulatoryDataExtraction(IServiceCollection services)
    {
        // Ukrainian legal requirements
        services.AddScoped<UkrainianLegalRequirementParser>();
        services.AddScoped<ILegalRequirementExtractor, LegalRequirementExtractor>();

        // General regulatory data
        services.AddScoped<EurLexAirQualityParser>();
        services.AddScoped<IRegulatoryDataExtractor, RegulatoryDataExtractor>();

        // Annex III - Section A.1: quantitative sampling point requirements
        services.AddScoped<EurLexSamplingPointsParser>();
        services.AddScoped<
            ISamplingPointRequirementExtractor,
            SamplingPointRequirementExtractor>();

        // Annex III - Section A: qualitative sampling point rules
        services.AddScoped<EurLexSamplingPointRulesParser>();
        services.AddScoped<
            ISamplingPointRuleExtractor,
            SamplingPointRuleExtractor>();

        // Annex III - Section B: average exposure sampling points
        services.AddScoped<EurLexAverageExposureSamplingPointsParser>();
        services.AddScoped<
            IAverageExposureSamplingPointsExtractor,
            AverageExposureSamplingPointsExtractor>();

        // Annex III - Section C: critical levels and ozone sampling points
        services.AddScoped<EurLexSectionCSamplingPointsParser>();
        services.AddScoped<
            ISectionCSamplingPointsExtractor,
            SectionCSamplingPointsExtractor>();

        // Other regulatory parsers
        services.AddScoped<EurLexCriticalLevelsParser>();
        services.AddScoped<EurLexExposureParser>();
        services.AddScoped<EurLexAssessmentThresholdsParser>();
        services.AddScoped<EurLexThresholdsParser>();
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
