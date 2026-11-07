using EduCore.Domain.Roles;
using Microsoft.EntityFrameworkCore;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class RoleRepository : Repository<Role>, IRoleRepository
    {
        public RoleRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Role?> GetByNameAsync(Name name, CancellationToken cancellation = default)
            => await _dbContext.Set<Role>()
            .FirstOrDefaultAsync( r => r.Name == name, cancellation);
    }
}
