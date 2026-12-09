using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations;

public class QuoteConfiguration : IEntityTypeConfiguration<Quote>
{
    public void Configure(EntityTypeBuilder<Quote> builder)
    {
        builder.ToTable("Quotes");
        builder.HasKey(q => q.Id);

        builder.HasIndex(q => q.QuoteRequestProfessionalId)
            .IsUnique();

        builder.Property(q => q.Amount)
            .HasPrecision(18, 2);
        builder.Property(q => q.EstimatedDuration)
            .IsRequired()
            .HasMaxLength(100);
        builder.Property(q => q.Comments)
            .HasMaxLength(1000);
        builder.Property(q => q.Status)
            .IsRequired();

        builder.HasOne(q => q.QuoteRequestProfessional)
            .WithOne(p => p.Quote)
            .HasForeignKey<Quote>(q => q.QuoteRequestProfessionalId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
