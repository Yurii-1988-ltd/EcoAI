using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Configurations;

/// <summary>
/// Configures the database mapping for sampling point rules.
/// </summary>
internal sealed class SamplingPointRuleConfiguration
    : IEntityTypeConfiguration<SamplingPointRule>
{
    /// <summary>
    /// Configures the sampling point rule entity.
    /// </summary>
    /// <param name="builder">The entity type builder.</param>
    public void Configure(EntityTypeBuilder<SamplingPointRule> builder)
    {
        builder.ToTable("SamplingPointRules");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DocumentId)
            .IsRequired();

        builder.Property(x => x.RuleType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(4000)
            .IsRequired();

        builder.Property(x => x.PollutantGroup)
            .HasMaxLength(200);

        builder.Property(x => x.LocationType)
            .HasMaxLength(200);

        builder.Property(x => x.SourceDocument)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Annex)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Section)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Point)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.AdditionalCondition)
            .HasMaxLength(2000);

        builder.Property(x => x.ExtractedAtUtc)
            .IsRequired();

        builder.Property(x => x.ExtractionVersion)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(x => x.DocumentId);

        builder.HasIndex(x => new
        {
            x.DocumentId,
            x.RuleType
        });
    }
}