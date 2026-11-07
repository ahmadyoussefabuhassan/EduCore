using EduCore.Domain.Students;
using Microsoft.EntityFrameworkCore;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class StudentRepository : Repository<Student>, IStudentRepository
    {
        public StudentRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
            => await _dbContext.Set<Student>().CountAsync(cancellationToken);
    }
}
