
using EcoAI.Agent.Application;
using EcoAI.Agent.Application.Abstractions.Agents;
using EcoAI.Agent.Application.Abstractions.Knowledge;
using EcoAI.Agent.Application.Abstractions.LLM;
using EcoAI.Agent.Infrastructure.Configuration;
using EcoAI.Agent.Infrastructure.LLM;
using Microsoft.Extensions.Options;
using OpenAI.Chat;


namespace EcoAI.Agent.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAgentModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddEcoAIAgentApplication();
        services.AddAgentInfrastructure(configuration);

        return services;
    }

    public static IServiceCollection AddAgentInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var provider = configuration["AI:Provider"];

        if (string.Equals(provider, "Ollama", StringComparison.OrdinalIgnoreCase))
        {
            services.Configure<OllamaOptions>(
                configuration.GetSection(OllamaOptions.SectionName));

            services.AddHttpClient<OllamaService>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<OllamaOptions>>().Value;

                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromMinutes(5);
            });

            services.AddScoped<ILLMService>(
                sp => sp.GetRequiredService<OllamaService>());
        }
        else if (string.Equals(provider, "OpenAI", StringComparison.OrdinalIgnoreCase))
        {
            services.Configure<OpenAIOptions>(
                configuration.GetSection(OpenAIOptions.SectionName));

            services.AddSingleton<ChatClient>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<OpenAIOptions>>().Value;

                if (string.IsNullOrWhiteSpace(options.ApiKey))
                    throw new InvalidOperationException(
                        "OpenAI API key is not configured.");

                return new ChatClient(
                    model: options.Model,
                    apiKey: options.ApiKey);
            });

            services.AddScoped<ILLMService, OpenAIService>();
        

        }
        else
        {
            throw new InvalidOperationException(
                $"Unsupported AI provider: '{provider}'. " +
                "Supported providers: Ollama, OpenAI.");
        }

        services.AddScoped<IEcoAIAgent, EcoAIAgent>();

        return services;
    }
}
