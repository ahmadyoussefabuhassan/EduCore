using EduCore.Domain.Categories;
using EduCore.Domain.Courses;
using Microsoft.EntityFrameworkCore;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<bool> HasRelatedDataAsync(Guid categoryId, CancellationToken cancellationToken = default)
            => await _dbContext.Set<Course>()
            .AsNoTracking()
            .AnyAsync(c => c.CategoryId == categoryId, cancellationToken);



        public async Task<bool> IsNameUniqueAsync(CategoryName name, CancellationToken cancellationToken = default)
            => await _dbContext.Set<Category>()
            .AsNoTracking()
            .AnyAsync(c => c.Name == name, cancellationToken);
    }
}
