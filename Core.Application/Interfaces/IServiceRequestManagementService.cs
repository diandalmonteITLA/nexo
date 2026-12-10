using Core.Application.DTOs.ServiceRequest;
using Core.Application.ViewModels.ServiceRequest;
using Core.Domain.Enums;

namespace Core.Application.Interfaces
{
    /// <summary>
    /// HU11: gestión de los servicios solicitados por los clientes, desde el punto de vista del profesional.
    /// Todos los métodos reciben el Id del usuario autenticado y solo operan sobre solicitudes asignadas a él.
    /// </summary>
    public interface IServiceRequestManagementService
    {
        Task<List<ManagedServiceRequestDto>> GetProfessionalRequestsAsync(
            string professionalUserId,
            ServiceRequestStatus? status,
            string? search,
            DateTime? dateFrom,
            DateTime? dateTo);

        Task<ServiceRequestDetailDto?> GetRequestDetailAsync(string professionalUserId, int requestId);

        Task<(bool HasError, string? Error)> ChangeStatusAsync(string professionalUserId, ChangeServiceRequestStatusViewModel vm);

        Task<(bool HasError, string? Error)> UpdateRequestAsync(string professionalUserId, EditManagedServiceRequestViewModel vm);
    }
}
