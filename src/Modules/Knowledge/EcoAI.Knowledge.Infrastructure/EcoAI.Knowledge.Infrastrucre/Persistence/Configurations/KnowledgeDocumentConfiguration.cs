
using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Configurations;

internal sealed class KnowledgeDocumentConfiguration
    : IEntityTypeConfiguration<KnowledgeDocument>
{
    public void Configure(EntityTypeBuilder<KnowledgeDocument> builder)
    {
        builder.ToTable("documents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
     .HasMaxLength(1000)
     .IsUnicode()
     .IsRequired();
       builder.Property(x => x.Content)
            .IsUnicode()
            .HasColumnType("nvarchar(max)");

        builder.Property(x => x.Description)
            .HasMaxLength(2000)
            .IsUnicode();

        builder.Property(x => x.Source)
            .HasMaxLength(250)
            .IsUnicode()
            .IsRequired();

        builder.Property(x => x.ExternalDocumentId)
            .HasColumnName("external_document_id")
            .HasMaxLength(100)
            .IsUnicode();

        builder.Property(x => x.ExternalUrl)
            .HasMaxLength(2000)
            .IsUnicode();

        builder.Property(x => x.PublishedAt);

        builder.Property(x => x.EffectiveFrom);

        builder.Property(x => x.EffectiveTo);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(x => new { x.Source, x.ExternalDocumentId })
            .IsUnique()
            .HasFilter("external_document_id IS NOT NULL");
    }
}
