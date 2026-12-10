using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations;

public class QuoteRequestConfiguration : IEntityTypeConfiguration<QuoteRequest>
{
    public void Configure(EntityTypeBuilder<QuoteRequest> builder)
    {
        builder.ToTable("QuoteRequests");
        builder.HasKey(r => r.Id);

        builder.HasIndex(r => r.ClientUserId);

        builder.Property(r => r.ClientUserId)
            .IsRequired()
            .HasMaxLength(450);
        builder.Property(r => r.Specialty)
            .IsRequired();
        builder.Property(r => r.Location)
            .IsRequired()
            .HasMaxLength(150);
        builder.Property(r => r.Description)
            .IsRequired()
            .HasMaxLength(1024);
        builder.Property(r => r.Status)
            .IsRequired();

        builder.HasMany(r => r.Recipients)
            .WithOne(p => p.QuoteRequest)
            .HasForeignKey(p => p.QuoteRequestId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Images)
            .WithOne(i => i.QuoteRequest)
            .HasForeignKey(i => i.QuoteRequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
