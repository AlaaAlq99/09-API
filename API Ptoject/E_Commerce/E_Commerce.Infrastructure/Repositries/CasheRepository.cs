

using E_Commerce.Domain.Contracts;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using IDatabase = StackExchange.Redis.IDatabase;

namespace E_Commerce.Infrastructure.Repositries
{
    public class CasheRepository : ICacheRepository
    {
        private readonly IDatabase _database;

        public CasheRepository(IConnectionMultiplexer database)
        {
            _database = database.GetDatabase();
        }

        public async Task<string?> GetAsync(string key)
        {
           var value =await _database.StringGetAsync(key);
            return value.IsNullOrEmpty ? null : value.ToString();
        }

        public async Task SetAsync(string key, string value, TimeSpan? TTL = null)
        {
            await _database.StringSetAsync(key, value, TTL ?? TimeSpan.FromDays(2));
        }
    }
}
