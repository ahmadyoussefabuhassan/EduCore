using EduCore.Domain.Courses;
using EduCore.Domain.Instructors;
using Microsoft.EntityFrameworkCore;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class InstructorRepository : Repository<Instructor>, IInstructorRepository
    {
        public InstructorRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<int> GetCountInstructorAsync(CancellationToken cancellationToken = default)
            => await _dbContext.Set<Instructor>().CountAsync(cancellationToken);

        public async Task<bool> HasRelatedDataAsync(Guid instructorId, CancellationToken cancellationToken = default)
            => await _dbContext.Set<Course>()
            .AsNoTracking()
            .AnyAsync(i => i.InstructorId == instructorId, cancellationToken);
    }
}
