using EduCore.Application.Abstractions.Hashing;


namespace EduCore.Infrastructure.Hashing
{
    internal sealed class PasswordHashingService : IPasswordHashingService
    {
        public string GetPasswordHash(string password)
            => BCrypt.Net.BCrypt.HashPassword(password, 13);

        public bool VerifyPasswordHash(string password, string passwordHash)
            => BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }
}
