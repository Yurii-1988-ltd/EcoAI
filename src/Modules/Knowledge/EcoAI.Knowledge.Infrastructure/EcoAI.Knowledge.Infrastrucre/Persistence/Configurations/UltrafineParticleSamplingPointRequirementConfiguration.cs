using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Configurations;

/// <summary>
/// Configures the database mapping for ultrafine particle sampling point requirements.
/// </summary>
internal sealed class UltrafineParticleSamplingPointRequirementConfiguration
    : IEntityTypeConfiguration<UltrafineParticleSamplingPointRequirement>
{
    /// <summary>
    /// Configures the ultrafine particle sampling point requirement entity.
    /// </summary>
    /// <param name="builder">The entity type builder.</param>
    public void Configure(
        EntityTypeBuilder<UltrafineParticleSamplingPointRequirement> builder)
    {
        builder.ToTable("UltrafineParticleSamplingPointRequirements");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DocumentId)
            .IsRequired();

        builder.Property(x => x.RequirementType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Pollutant)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.MinimumSamplingPoints)
            .IsRequired();

        builder.Property(x => x.PopulationPerSamplingPoint)
            .IsRequired();

        builder.Property(x => x.MinimumPopulationThreshold)
            .IsRequired();

        builder.Property(x => x.CanCoincideWithParticulateMatterOrNitrogenDioxide)
            .IsRequired();

        builder.Property(x => x.LocationCondition)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(x => x.ExclusionCondition)
            .HasMaxLength(2000);

        builder.Property(x => x.MeasurementCondition)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(x => x.SitingCondition)
            .HasMaxLength(2000)
            .IsRequired();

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
            .HasMaxLength(100);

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
            x.Pollutant
        });
    }
}