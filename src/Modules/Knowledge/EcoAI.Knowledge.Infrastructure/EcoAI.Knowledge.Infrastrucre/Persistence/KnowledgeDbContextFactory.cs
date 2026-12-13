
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
            ?? "Server=(localdb)\\MSSQLLocalDB;Database=EcoAI;Integrated Security=True;TrustServerCertificate=True;Encrypt=True";

        var optionsBuilder = new DbContextOptionsBuilder<KnowledgeDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new KnowledgeDbContext(optionsBuilder.Options);
    }
}
