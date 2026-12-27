using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Configurations;

/// <summary>
/// Configures the database mapping for regulatory standards.
/// </summary>
internal sealed class RegulatoryStandardConfiguration
    : IEntityTypeConfiguration<RegulatoryStandard>
{
    /// <summary>
    /// Configures the regulatory standard entity.
    /// </summary>
    /// <param name="builder">The entity type builder.</param>
    public void Configure(EntityTypeBuilder<RegulatoryStandard> builder)
    {
        builder.ToTable("RegulatoryStandards", "knowledge");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DocumentId)
            .IsRequired();

        builder.Property(x => x.Pollutant)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.CasNumber)
            .HasMaxLength(50);

        builder.Property(x => x.StandardType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.AveragingPeriod)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Value)
            .HasPrecision(18, 6)
            .IsRequired();

        builder.Property(x => x.Unit)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.AllowedExceedances);

        builder.Property(x => x.ComplianceDeadline)
            .HasMaxLength(100);

        builder.Property(x => x.SourceDocument)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Annex)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Section)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Table)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.ProtectionObjective)
            .HasMaxLength(200);

        builder.Property(x => x.AveragingPeriodYears);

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
            x.Pollutant,
            x.StandardType
        });
    }
}