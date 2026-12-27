using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Configurations;

/// <summary>
/// Configures the database mapping for critical level sampling point requirements.
/// </summary>
internal sealed class CriticalLevelSamplingPointRequirementConfiguration
    : IEntityTypeConfiguration<CriticalLevelSamplingPointRequirement>
{
    /// <summary>
    /// Configures the critical level sampling point requirement entity.
    /// </summary>
    /// <param name="builder">The entity type builder.</param>
    public void Configure(
        EntityTypeBuilder<CriticalLevelSamplingPointRequirement> builder)
    {
        builder.ToTable("CriticalLevelSamplingPointRequirements");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DocumentId)
            .IsRequired();

        builder.Property(x => x.RequirementType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PollutantGroup)
            .HasMaxLength(200);

        builder.Property(x => x.AreaPerSamplingPointKm2)
            .HasPrecision(18, 4);

        builder.Property(x => x.ApplicabilityCondition)
            .HasMaxLength(2000);

        builder.Property(x => x.AssessmentCondition)
            .HasMaxLength(2000);

        builder.Property(x => x.SpecialCondition)
            .HasMaxLength(2000);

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

        builder.Property(x => x.ExtractedAtUtc)
            .IsRequired();

        builder.Property(x => x.ExtractionVersion)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(x => x.DocumentId);

        builder.HasIndex(x => new
        {
            x.DocumentId,
            x.RequirementType,
            x.PollutantGroup
        });
    }
}