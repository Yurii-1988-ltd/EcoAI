
using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Configurations;

/// <summary>
/// Configures the database mapping for legal requirements.
/// </summary>
internal sealed class LegalRequirementConfiguration
    : IEntityTypeConfiguration<LegalRequirement>
{
    /// <summary>
    /// Configures the legal requirement entity.
    /// </summary>
    /// <param name="builder">The entity type builder.</param>
    public void Configure(EntityTypeBuilder<LegalRequirement> builder)
    {
        builder.ToTable("LegalRequirements", "knowledge");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.DocumentId)
            .IsRequired();

        builder.Property(x => x.Article)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Title)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Content)
            .IsRequired();

        builder.Property(x => x.RequirementType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.SourceDocument)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.RelatedArticle)
            .HasMaxLength(100);

        builder.Property(x => x.LegalReference)
            .HasMaxLength(1000);

        builder.Property(x => x.ExtractedAtUtc)
            .IsRequired();

        builder.Property(x => x.ExtractionVersion)
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(x => x.DocumentId);

        builder.HasIndex(x => new
        {
            x.DocumentId,
            x.Article,
            x.RequirementType
        });
    }
}
