

using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;
using System.Text.Json;

namespace E_Commerce.Application.Services
{
    public class CasheServices : ICasheService
    {
        private readonly ICacheRepository _cacheRepository;

        public CasheServices(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }

        public async Task<string?> GetCacheAsync(string key) => await _cacheRepository.GetAsync(key);


        public async Task SetCacheAsync(string key, object value, TimeSpan? TTL = null)
        {
           var jsonData = JsonSerializer.Serialize(value);
           await  _cacheRepository.SetAsync(key, jsonData, TTL);
        }
    }
}
