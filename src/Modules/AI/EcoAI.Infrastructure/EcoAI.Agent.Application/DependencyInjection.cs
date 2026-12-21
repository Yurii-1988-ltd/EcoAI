

using EcoAI.Agent.Application.Features.AskAgent;
using Microsoft.Extensions.DependencyInjection;

namespace EcoAI.Agent.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddEcoAIAgentApplication(
      this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
           cfg.RegisterServicesFromAssembly(
               typeof(AskAgentCommandHandler).Assembly));
        return services;
    }
}
