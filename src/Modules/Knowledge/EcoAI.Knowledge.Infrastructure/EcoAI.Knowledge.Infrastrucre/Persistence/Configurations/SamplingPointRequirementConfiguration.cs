using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Configurations;

/// <summary>
/// Configures the database mapping for sampling point requirements.
/// </summary>
internal sealed class SamplingPointRequirementConfiguration
    : IEntityTypeConfiguration<SamplingPointRequirement>
{
    /// <summary>
    /// Configures the sampling point requirement entity.
    /// </summary>
    /// <param name="builder">The entity type builder.</param>
    public void Configure(EntityTypeBuilder<SamplingPointRequirement> builder)
    {
        builder.ToTable("SamplingPointRequirements");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DocumentId)
            .IsRequired();

        builder.Property(x => x.MeasurementType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PollutantGroup)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.PopulationRange)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.MinimumPopulationThousands);

        builder.Property(x => x.MaximumPopulationThousands);

        builder.Property(x => x.MinimumSamplingPoints);

        builder.Property(x => x.ReductionPercentage);

        builder.Property(x => x.AdditionalSamplingPointRule)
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

        builder.Property(x => x.Table)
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
            x.MeasurementType,
            x.PollutantGroup
        });
    }
}