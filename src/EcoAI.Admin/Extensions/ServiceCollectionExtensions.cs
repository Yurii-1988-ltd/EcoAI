
namespace EcoAI.Admin.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAdminServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services
            .AddOptions<ApiSettings>()
            .BindConfiguration(ApiSettings.SectionName)
            .Validate(
                settings => Uri.TryCreate(
                    settings.ApiBaseUrl,
                    UriKind.Absolute,
                    out _),
                "ApiBaseUrl must be a valid absolute URI.")
            .ValidateOnStart();

        services.AddHttpClient<IKnowledgeApiClient, KnowledgeApiClient>(
            (serviceProvider, client) =>
            {
                var settings = serviceProvider
                    .GetRequiredService<IOptions<ApiSettings>>()
                    .Value;

                client.BaseAddress = new Uri(settings.ApiBaseUrl);
            });

        return services;
    }
}