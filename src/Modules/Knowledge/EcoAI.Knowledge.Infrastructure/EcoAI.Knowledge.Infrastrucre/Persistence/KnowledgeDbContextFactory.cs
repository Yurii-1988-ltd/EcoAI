using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;


namespace EcoAI.Knowledge.Infrastrucre.Persistence;

internal sealed class KnowledgeDbContextFactory
 : IDesignTimeDbContextFactory<KnowledgeDbContext>
{
    public KnowledgeDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ECOAI_CONNECTION_STRING")
            ?? "Host=localhost;Port=5432;Database=ecoai;Username=postgres;Password=postgres";

        var optionsBuilder = new DbContextOptionsBuilder<KnowledgeDbContext>();

        optionsBuilder.UseNpgsql(connectionString);

        return new KnowledgeDbContext(optionsBuilder.Options);
    }
}
