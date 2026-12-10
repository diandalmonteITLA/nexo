using Core.Application.DTOs.Notification;

namespace Core.Application.Interfaces
{
    public interface INotificationService
    {
        /// <summary>Devuelve las notificaciones no leídas del usuario y las marca como leídas.</summary>
        Task<List<UserNotificationDto>> GetUnreadAndMarkAsReadAsync(string userId);
    }
}
