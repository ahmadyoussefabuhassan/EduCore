using EduCore.Application.Abstractions.Email;

namespace EduCore.Infrastructure.Email
{
    internal sealed class EmailService : IEmailService
    {
        public Task SandEmailAynce(string to, string subject, string body, CancellationToken cancellation = default)
        {
            return Task.CompletedTask;
        }
    }
}
