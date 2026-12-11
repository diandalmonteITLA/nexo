using Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface IUserNotificationRepository : IGenericRepository<UserNotification>
    {
        Task<List<UserNotification>> GetUnreadByUserIdAsync(string userId);
        Task MarkAsReadAsync(IEnumerable<UserNotification> notifications);
    }
}
