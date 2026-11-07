using EduCore.Domain.Courses;
using Microsoft.EntityFrameworkCore;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class CourseRepository : Repository<Course>, ICourseRepository
    {
        public CourseRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public override async Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => await _dbContext.Set<Course>()
            .Include(c=>c.Category)
            .Include(i => i.Instructor)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }
}
