using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations;

public class ProfessionalProfileEntityConfiguration : IEntityTypeConfiguration<ProfessionalProfile>
{
    public void Configure(EntityTypeBuilder<ProfessionalProfile> builder)
    {
        // Table & Primary Key
        builder.ToTable("ProfessionalProfiles");
        builder.HasKey(p => p.Id);

        // Indexes
        builder.HasIndex(p => p.UserId).IsUnique();

        // Property Configurations
        builder.Property(p => p.UserId)
            .IsRequired()
            .HasMaxLength(450);
        builder.Property(p => p.Description)
            .HasMaxLength(1024);
        builder.Property(p => p.Specialty)
            .IsRequired();
        builder.Property(p => p.Location)
            .HasMaxLength(150);
        builder.Property(p => p.AverageRating)
            .HasPrecision(3, 2);
        builder.Property(p => p.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        // builder.Property(p => p.ProfilePictureUrl)
        //    .HasMaxLength(500);

        // Relationships
        // builder.HasMany(p => p.Pictures)
        //     .WithOne(pic => pic.ProfessionalProfile)
        //     .HasForeignKey(pic => pic.ProfessionalProfileId)
        //     .OnDelete(DeleteBehavior.Cascade);
        //
        // builder.HasMany(p => p.Reviews)
        //     .WithOne(r => r.ProfessionalProfile)
        //     .HasForeignKey(r => r.ProfessionalProfileId)
        //     .OnDelete(DeleteBehavior.Cascade);
    }
}
