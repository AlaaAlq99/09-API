

namespace E_Commerce.Application.Contracts
{
    public interface ICasheService
    {
        Task<string?> GetCacheAsync(string key);

        Task SetCacheAsync(string key, object value, TimeSpan? TTL = default);

    }
}
