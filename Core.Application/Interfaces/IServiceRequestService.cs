using Core.Application.DTOs.ServiceRequest;
using Core.Application.ViewModels.ServiceRequest;

namespace Core.Application.Interfaces
{
    public interface IServiceRequestService
    {
        Task<bool> CompleteAsync(int requestId, string professionalUserId);
        Task<(bool HasError, string? Error)> CreateAsync(CreateServiceRequestViewModel vm, string clientId);
        Task<List<ServiceRequestDto>> GetClientRequestsAsync(string clientId);
        Task<List<ServiceRequestDto>> GetProfessionalRequestsAsync(string professionalUserId);
        Task<List<ProfessionalOptionDto>> GetActiveProfessionalsAsync();
    }
}
