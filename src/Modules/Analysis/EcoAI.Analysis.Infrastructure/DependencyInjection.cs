
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EcoAI.Analysis.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAnalysisModule(
       this IServiceCollection services,
       IConfiguration configuration)
        {
            return services;
        }
    }
}
