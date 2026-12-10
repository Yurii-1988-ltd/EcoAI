
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EcoAI.Analysis.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAnalysisInfrastructure(
       this IServiceCollection services,
       IConfiguration configuration)
        {
            return services;
        }
    }
}
