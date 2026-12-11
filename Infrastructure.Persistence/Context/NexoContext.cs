using System.Reflection;
using Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Context;

public class NexoContext : DbContext
{
    public NexoContext(DbContextOptions<NexoContext> options) : base(options) { }

    public DbSet<ProfessionalProfile> ProfessionalProfiles { get; set; }
    public DbSet<ServiceRequest> ServiceRequests { get; set; }
    public DbSet<ServiceReview> ServiceReviews { get; set; }
    public DbSet<ServiceReviewPhoto> ServiceReviewPhotos { get; set; }
    public DbSet<ReviewReport> ReviewReports { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<UserNotification> UserNotifications { get; set; }
    public DbSet<QuoteRequest> QuoteRequests { get; set; }
    public DbSet<QuoteRequestProfessional> QuoteRequestProfessionals { get; set; }
    public DbSet<Quote> Quotes { get; set; }
    public DbSet<QuoteRequestImage> QuoteRequestImages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
