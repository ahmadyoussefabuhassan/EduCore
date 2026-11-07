using EduCore.Application.Abstractions.Cashing;
using StackExchange.Redis;
using System.Text.Json;

namespace EduCore.Infrastructure.Cashing
{
    internal sealed class CasheService : ICasheService
    {
        private readonly IDatabase _database;

        public CasheService(IConnectionMultiplexer connectionMultiplexer)
        {
            _database = connectionMultiplexer.GetDatabase();
        }

        public async Task<T?> GetAsync<T>(string key, CancellationToken cancellation = default)
        {
            var value = await _database.StringGetAsync(key);
            if (value.IsNullOrEmpty)
            {
                return default;
            }
            return JsonSerializer.Deserialize<T>(value);
        }

        public async Task RemoveAsync(string key, CancellationToken cancellation = default)
        {
            var value = await _database.StringGetAsync(key);
            if (value.IsNullOrEmpty)
            {
                return;
            }
            await _database.KeyDeleteAsync(key);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expirationTime = null, CancellationToken cancellation = default)
        {
            var serializedValue = JsonSerializer.Serialize(value);
            if(expirationTime.HasValue)
            {
                await _database.StringSetAsync(key, serializedValue, expirationTime.Value);
                return;
            }
            await _database.StringSetAsync(key, serializedValue );
        }

    }
}
