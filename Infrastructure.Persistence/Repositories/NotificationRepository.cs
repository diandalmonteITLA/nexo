using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly NexoContext _context;

        public NotificationRepository(NexoContext context) => _context = context;

        public async Task AddAsync(Notification notification)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        public Task<List<Notification>> GetByUserIdAsync(string userId)
        {
            return _context.Notifications.AsNoTracking()
                .Where(item => item.UserId == userId)
                .OrderByDescending(item => item.CreatedAt)
                .Take(50)
                .ToListAsync();
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            var unread = await _context.Notifications
                .Where(item => item.UserId == userId && !item.IsRead)
                .ToListAsync();
            unread.ForEach(item => item.IsRead = true);
            await _context.SaveChangesAsync();
        }
    }
}
