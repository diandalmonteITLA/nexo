using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations
{
    public class ServiceReviewPhotoEntityConfiguration : IEntityTypeConfiguration<ServiceReviewPhoto>
    {
        public void Configure(EntityTypeBuilder<ServiceReviewPhoto> builder)
        {
            builder.ToTable("ServiceReviewPhotos");
            builder.HasKey(photo => photo.Id);
            builder.Property(photo => photo.Url)
                .IsRequired()
                .HasMaxLength(500);
        }
    }
}
