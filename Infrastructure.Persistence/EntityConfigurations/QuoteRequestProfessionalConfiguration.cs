using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations;

public class QuoteRequestProfessionalConfiguration : IEntityTypeConfiguration<QuoteRequestProfessional>
{
    public void Configure(EntityTypeBuilder<QuoteRequestProfessional> builder)
    {
        builder.ToTable("QuoteRequestProfessionals");
        builder.HasKey(p => p.Id);

        builder.HasIndex(p => new { p.QuoteRequestId, p.ProfessionalProfileId })
            .IsUnique();

        builder.Property(p => p.Status)
            .IsRequired();

        builder.HasOne(p => p.ProfessionalProfile)
            .WithMany()
            .HasForeignKey(p => p.ProfessionalProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
