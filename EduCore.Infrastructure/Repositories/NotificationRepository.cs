using EduCore.Domain.Notifications;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class NotificationRepository : Repository<Notification>, INotificationRepository
    {
        public NotificationRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
