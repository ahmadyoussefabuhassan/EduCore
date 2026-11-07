using EduCore.Domain.Certificates;

namespace EduCore.Infrastructure.Repositories
{
    internal sealed class CertificateRepository : Repository<Certificate>, ICertificateRepository
    {
        public CertificateRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
