using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class UserNotificationRepository : GenericRepository<UserNotification>, IUserNotificationRepository
    {
        public UserNotificationRepository(NexoContext context) : base(context)
        {
        }

        public Task<List<UserNotification>> GetUnreadByUserIdAsync(string userId)
        {
            return _dbContext.UserNotifications
                .Where(notification => notification.UserId == userId && !notification.IsRead)
                .OrderByDescending(notification => notification.CreatedAt)
                .ToListAsync();
        }

        public async Task MarkAsReadAsync(IEnumerable<UserNotification> notifications)
        {
            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}
