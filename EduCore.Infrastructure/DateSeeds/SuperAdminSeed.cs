using EduCore.Domain.Roles;
using EduCore.Domain.Users;
using Microsoft.EntityFrameworkCore;

namespace EduCore.Infrastructure.DateSeeds
{
    public static class SuperAdminSeed 
    {
        public static async Task SeedSuperAdminAsync(ApplicationDbContext dbContext)
        {
            var superadminEmail = "superadmin@EduCore.com";
            var superadminRole = await dbContext.Set<Role>()
                 .FirstOrDefaultAsync(r => r.Name == Name.SuperAdmin);
            if (superadminRole is null)
                throw new ApplicationException("System Error: SuperAdmin role not found. Please run RoleSeed first.");
            var superadminEmailObject = new Domain.Users.Email(superadminEmail);
            var superadminExists = await dbContext.Set<User>()
            .AnyAsync(u => u.Email == superadminEmailObject);
            if (!superadminExists)
            {
                var superadminUser = User.Create(
                    new FirstName("Super"),
                    new LastName("Admin"),
                    superadminEmailObject,
                    new PasswordHash("SuperAdmin123!"),
                    new PhoneNumber("+1234567890"),
                    new Address("123 Admin St, Admin City, Admin Country"),
                    superadminRole.Id
                );
                await dbContext.Set<User>().AddAsync(superadminUser);
                await dbContext.SaveChangesAsync();
            }
        }

    }
}
