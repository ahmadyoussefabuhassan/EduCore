using EduCore.Domain.Roles;
using Microsoft.EntityFrameworkCore;

namespace EduCore.Infrastructure.DateSeeds
{
    public static class RolesSeed
    {
        public static async Task SeedRolesAsync(ApplicationDbContext dbContext)
        {
            if(!await dbContext.Set<Role>().AnyAsync())
            {
                var roles = new List<Role>
                {
                    Role.CreateSystemRole(Name.SuperAdmin),
                    Role.CreateSystemRole(Name.Admin),
                    Role.CreateCustomRole(Name.Instructor),
                    Role.CreateCustomRole(Name.Student)
                };
                await dbContext.Set<Role>().AddRangeAsync(roles);
                await dbContext.SaveChangesAsync();
            }
        }
    }
}
