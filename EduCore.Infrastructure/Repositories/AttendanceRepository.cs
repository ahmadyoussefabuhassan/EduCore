using EduCore.Domain.Attendances;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class AttendanceRepository : Repository<Attendance>, IAttendanceRepository
    {
        public AttendanceRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
