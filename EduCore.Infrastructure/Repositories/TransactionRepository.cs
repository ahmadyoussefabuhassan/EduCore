using EduCore.Domain.Transactions;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class TransactionRepository : Repository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public override Task<Transaction?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return base.GetByIdAsync(id, cancellationToken);
        }
    }
}
