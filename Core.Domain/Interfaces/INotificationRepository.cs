using Core.Domain.Entities;

namespace Core.Domain.Interfaces
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);
        Task<List<Notification>> GetByUserIdAsync(string userId);
        Task MarkAllAsReadAsync(string userId);
    }
}
