

using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Configurations;

internal sealed class KnowledgeDocumentConfiguration : IEntityTypeConfiguration<KnowledgeDocument>
{
    public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<KnowledgeDocument> builder)
    {
        builder.ToTable("documents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.Source)
            .HasMaxLength(250)
            .IsRequired();

        builder.Property(x => x.ExternalUrl)
            .HasMaxLength(2000);

        builder.Property(x => x.PublishedAt);

        builder.Property(x => x.EffectiveFrom);

        builder.Property(x => x.EffectiveTo);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();
    }

}
