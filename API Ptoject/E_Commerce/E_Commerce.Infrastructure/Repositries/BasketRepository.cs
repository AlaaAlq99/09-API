
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;
using Microsoft.Extensions.Caching.Distributed;

namespace E_Commerce.Infrastructure.Repositries
{
    public class BasketRepository : IBasketRepository
    {
        private readonly IDistributedCache _distributedCache;

        public BasketRepository(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
        }
        public Task<CustomerBasket?> CreateOrUpdateBasketAsync(CustomerBasket basket, TimeSpan? TTL = null)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteBasketAsync(string basketId)
        {
            throw new NotImplementedException();
        }

        public Task<CustomerBasket?> GetBasketAsync(string basketId)
        {
            throw new NotImplementedException();
        }
    }
}
