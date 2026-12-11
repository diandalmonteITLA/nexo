using Core.Application.Interfaces;
using Core.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Core.Application
{
    public static class ServicesRegistration
    {
        public static void AddApplicationLayer(this IServiceCollection services)
        {
            services.AddScoped<IProfessionalProfileService, ProfessionalProfileService>();
            services.AddScoped<IServiceRequestService, ServiceRequestService>();
            services.AddScoped<IServiceRequestManagementService, ServiceRequestManagementService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<IServiceReviewService, ServiceReviewService>();
            services.AddScoped<IReputationService, ReputationService>();
            services.AddScoped<IQuoteRequestService, QuoteRequestService>();
        }
    }
}
