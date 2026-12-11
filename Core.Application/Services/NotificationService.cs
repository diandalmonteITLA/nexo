using Core.Application.DTOs.Notification;
using Core.Application.Interfaces;
using Core.Domain.Interfaces;

namespace Core.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IUserNotificationRepository _notificationRepository;

        public NotificationService(IUserNotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task<List<UserNotificationDto>> GetUnreadAndMarkAsReadAsync(string userId)
        {
            var unread = await _notificationRepository.GetUnreadByUserIdAsync(userId);
            if (unread.Count == 0)
            {
                return new List<UserNotificationDto>();
            }

            var result = unread.Select(n => new UserNotificationDto
            {
                Id = n.Id,
                ServiceRequestId = n.ServiceRequestId,
                Message = n.Message,
                CreatedAt = n.CreatedAt
            }).ToList();

            await _notificationRepository.MarkAsReadAsync(unread);
            return result;
        }
    }
}
