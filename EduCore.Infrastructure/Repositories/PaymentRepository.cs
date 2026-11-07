using EduCore.Domain.Payments;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class PaymentRepository : Repository<Payment>, IPaymentRepository
    {
        public PaymentRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
