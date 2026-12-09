using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.EntityConfigurations
{
    public class ServiceRequestEntityConfiguration : IEntityTypeConfiguration<ServiceRequest>
    {
        public void Configure(EntityTypeBuilder<ServiceRequest> builder)
        {
            builder.ToTable("ServiceRequests");

            builder.HasKey(sr => sr.Id);

            builder.Property(sr => sr.ClientId)
                .IsRequired();

            builder.Property(sr => sr.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(sr => sr.ScheduledTime)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(sr => sr.Address)
                .IsRequired()
                .HasMaxLength(250);

            builder.HasOne(sr => sr.ProfessionalProfile)
                .WithMany()
                .HasForeignKey(sr => sr.ProfessionalProfileId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}