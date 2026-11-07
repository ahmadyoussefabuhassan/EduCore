using EduCore.Application.Abstractions.Authentication;
using EduCore.Application.Abstractions.Cashing;
using EduCore.Application.Abstractions.Clock;
using EduCore.Application.Abstractions.Models;
using Microsoft.AspNetCore.Http;

namespace EduCore.Infrastructure.Authentication
{
    internal sealed class RefreshTokenService : IRefreshTokenService
    {
        private readonly ICasheService _casheService;
        private readonly IDateTimeProvider _dateTimeProvider;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public RefreshTokenService(ICasheService casheService, IDateTimeProvider dateTimeProvider, IHttpContextAccessor httpContextAccessor)
        {
            _casheService = casheService;
            _dateTimeProvider = dateTimeProvider;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<RefreshTokenCacheModel> CreateAndSaveTokenAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
            var now = _dateTimeProvider.Now;
            var expiresAt = now.AddDays(7); 
            var refreshToken = new RefreshTokenCacheModel(
                Guid.NewGuid(),
                userId,
                token,
                _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString(),
                _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString(),
                false,
                now,
                expiresAt
            );
            var cacheKey = $"refresh_token_{refreshToken.Id}";
            await _casheService.SetAsync(cacheKey, refreshToken, expiresAt - now, cancellationToken);
            return refreshToken;
        }
    }
}
