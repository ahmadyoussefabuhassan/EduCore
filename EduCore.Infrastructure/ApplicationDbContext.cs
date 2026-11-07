using EduCore.Domain.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace EduCore.Infrastructure
{
    public sealed class ApplicationDbContext : DbContext , IUnitOfWork
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entity in ChangeTracker.Entries<Entity>())
            {
                if(entity.State == EntityState.Added)
                { }
                if (entity.State == EntityState.Modified|| HasChangedOwnedEntities(entity))
                    entity.State = EntityState.Modified;
            }
            return base.SaveChangesAsync(cancellationToken);
        }
        private static bool HasChangedOwnedEntities(EntityEntry entry)
            => entry.References.Any(r =>
                r.TargetEntry != null &&
                r.TargetEntry.State == EntityState.Modified
            );
    }
}
