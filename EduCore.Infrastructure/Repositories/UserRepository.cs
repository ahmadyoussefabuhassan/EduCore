using EduCore.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace EduCore.Infrastructure.Repositories
{
    internal class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public override async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => await _dbContext.Set<User>().Include(u => u.Role)
                        .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        public async Task<User?> GetByEmailAsync(Domain.Users.Email email, CancellationToken cancellationToken)
            => await _dbContext.Set<User>().Include(u=> u.Role)
            .FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

        public async Task<int> GetCountAdminAsync(CancellationToken cancellationToken)
            => await _dbContext.Set<User>()
            .Include(u => u.Role.Name == Domain.Roles.Name.Admin)
            .CountAsync(cancellationToken);

        public async Task<int> GetCountSuperAdminAsync(CancellationToken cancellationToken)
            => await _dbContext.Set<User>()
            .Include(u => u.Role.Name == Domain.Roles.Name.SuperAdmin)
            .CountAsync(cancellationToken);


        public async Task<User?> IsEmailUniqueAsync(Domain.Users.Email email, CancellationToken cancellationToken)
            => await _dbContext.Set<User>()
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
    }
}
