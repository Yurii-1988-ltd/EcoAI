using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace EcoAI.Knowledge.Infrastrucre.Persistence;

public sealed class KnowledgeDbContext(
    DbContextOptions<KnowledgeDbContext> options)
    : DbContext(options)
{
    public DbSet<KnowledgeDocument> Documents => Set<KnowledgeDocument>();

    public DbSet<KnowledgeSource> Sources => Set<KnowledgeSource>();
    public DbSet<LegalRequirement> LegalRequirements => Set<LegalRequirement>();

    public DbSet<RegulatoryStandard> RegulatoryStandards
        => Set<RegulatoryStandard>();

    public DbSet<SamplingPointRequirement> SamplingPointRequirements
        => Set<SamplingPointRequirement>();

    public DbSet<SamplingPointRule> SamplingPointRules
        => Set<SamplingPointRule>();

    public DbSet<AverageExposureSamplingPointRequirement> AverageExposureSamplingPointRequirements
        => Set<AverageExposureSamplingPointRequirement>();

    public DbSet<CriticalLevelSamplingPointRequirement> CriticalLevelSamplingPointRequirements
        => Set<CriticalLevelSamplingPointRequirement>();

    public DbSet<UltrafineParticleSamplingPointRequirement> UltrafineParticleSamplingPointRequirements
        => Set<UltrafineParticleSamplingPointRequirement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("knowledge");

        modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);
    }
}