using EduCore.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EduCore.Infrastructure.Repositories
{
    internal class Repository<TEntity> : IRepository<TEntity> where TEntity : Entity
    {
        protected readonly ApplicationDbContext _dbContext;
        protected Repository(ApplicationDbContext dbContext)
            => _dbContext = dbContext;
        public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
            => await _dbContext.Set<TEntity>().AddAsync(entity, cancellationToken);

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await _dbContext.Set<TEntity>().FindAsync(id);
            if (entity is not null)
            {
                _dbContext.Set<TEntity>().Remove(entity);
            }
        }
        public virtual async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
            => await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync(cancellationToken);

        public IQueryable<TEntity> GetAllQueryable(CancellationToken cancellationToken = default)
           => _dbContext.Set<TEntity>().AsNoTracking();

        public virtual async Task<IQueryable<TEntity>> GetAllQueryableAsync(CancellationToken cancellationToken = default)
            => await Task.FromResult(_dbContext.Set<TEntity>().AsNoTracking());

        public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => await _dbContext.Set<TEntity>().FirstOrDefaultAsync(x => x.Id == id , cancellationToken);

        public Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            _dbContext.Set<TEntity>().Update(entity);
            return Task.CompletedTask;
        }
    }
}
