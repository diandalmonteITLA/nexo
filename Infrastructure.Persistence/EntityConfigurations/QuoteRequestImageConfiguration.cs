using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations;

public class QuoteRequestImageConfiguration : IEntityTypeConfiguration<QuoteRequestImage>
{
    public void Configure(EntityTypeBuilder<QuoteRequestImage> builder)
    {
        builder.ToTable("QuoteRequestImages");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.FilePath)
            .IsRequired()
            .HasMaxLength(500);
        builder.Property(i => i.OriginalFileName)
            .HasMaxLength(255);
    }
}
