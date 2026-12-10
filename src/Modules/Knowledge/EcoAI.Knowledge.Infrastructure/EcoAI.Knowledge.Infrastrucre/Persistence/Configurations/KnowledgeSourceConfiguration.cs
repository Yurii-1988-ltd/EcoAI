

using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Configurations
{
    internal sealed class KnowledgeSourceConfiguration : IEntityTypeConfiguration<KnowledgeSource>
    {
        public void Configure(EntityTypeBuilder<KnowledgeSource> builder)
        {
            builder.ToTable("sources");
            builder.HasKey(s => s.Id);
            builder.Property(x => x.Name)
          .HasMaxLength(250)
          .IsRequired();

            builder.Property(x => x.BaseUrl)
                .HasMaxLength(2000)
                .IsRequired();

            builder.Property(x => x.Type)
                .HasConversion<int>()
                .IsRequired();
            builder.Property(x => x.IsActive)
           .IsRequired();

            builder.Property(x => x.CreatedAtUtc)
                .IsRequired();

            builder.HasIndex(x => x.BaseUrl)
                .IsUnique();


        }

    }
}
