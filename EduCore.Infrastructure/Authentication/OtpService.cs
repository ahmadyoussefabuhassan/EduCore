using EduCore.Application.Abstractions.Authentication;
using EduCore.Application.Abstractions.Cashing;
using EduCore.Domain.Users;

namespace EduCore.Infrastructure.Authentication
{
    internal sealed class OtpService : IOtpService
    {
        private readonly ICasheService _casheService;

        public OtpService(ICasheService casheService)
        {
            _casheService = casheService;
        }

        public async Task<string> GenerateAndSaveOtpAsync(string Email, CancellationToken cancellationToken = default)
        {
            string normalizedEmail = Email.Trim().ToLowerInvariant();
            string otp = new Random().Next(100000, 999999).ToString();
            await _casheService.SetAsync($"password-reset:{normalizedEmail}", otp, TimeSpan.FromMinutes(5), cancellationToken);
            return otp;
        }

        public async Task<bool> VerifyOtpAsync(string Email, string code, CancellationToken cancellationToken = default)
        {
            string normalizedEmail = Email.Trim().ToLowerInvariant();
            var key = $"password-reset:{normalizedEmail}";
            var cachedCode = await _casheService.GetAsync<string>(key, cancellationToken);
            if(string.IsNullOrEmpty(cachedCode) || cachedCode != code)
                return false;
            await _casheService.RemoveAsync(key, cancellationToken);
            return true;
        }
    }
}
