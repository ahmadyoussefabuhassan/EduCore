using EduCore.Domain.Sessions;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class SessionRepository : Repository<Session>, ISessionRepository
    {
        public SessionRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
