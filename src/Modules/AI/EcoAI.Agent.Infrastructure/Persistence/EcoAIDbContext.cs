

using Microsoft.EntityFrameworkCore;

namespace EcoAI.Agent.Infrastructure.Persistence
{
    internal sealed class EcoAIDbContext : DbContext
    {
        public EcoAIDbContext(DbContextOptions<EcoAIDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EcoAIDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
