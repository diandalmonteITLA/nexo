using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations
{
    public class ServiceReviewEntityConfiguration : IEntityTypeConfiguration<ServiceReview>
    {
        public void Configure(EntityTypeBuilder<ServiceReview> builder)
        {
            builder.ToTable("ServiceReviews", table =>
                table.HasCheckConstraint("CK_ServiceReviews_Rating", "[Rating] >= 1 AND [Rating] <= 5"));

            builder.HasKey(review => review.Id);

            builder.Property(review => review.ReviewerUserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(review => review.RevieweeUserId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(review => review.Comment)
                .HasMaxLength(500);

            builder.HasIndex(review => new { review.ServiceRequestId, review.ReviewerUserId })
                .IsUnique()
                .HasDatabaseName("UX_ServiceReviews_ServiceRequest_Reviewer");

            builder.HasOne(review => review.ServiceRequest)
                .WithMany()
                .HasForeignKey(review => review.ServiceRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(review => review.Photos)
                .WithOne(photo => photo.ServiceReview)
                .HasForeignKey(photo => photo.ServiceReviewId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
