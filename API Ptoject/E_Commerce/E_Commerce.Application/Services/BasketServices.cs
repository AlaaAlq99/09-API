

using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;

namespace E_Commerce.Application.Services
{
    public class BasketServices : IBasketServices
    {
        public readonly IBasketRepository _basketRepository;
        public readonly IMapper _mapper;

        public BasketServices(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }

        public async Task<Result<BasketDTO>> CreateOrUpateBasketAsync(BasketDTO basket, TimeSpan? TTL = null)
        {
            var CustomerBasket = _mapper.Map<CustomerBasket>(basket);  
            var basketResult =  await  _basketRepository.CreateOrUpdateBasketAsync(CustomerBasket, TTL);
            return basketResult == null ? Result<BasketDTO>.Fail(Error.Failure("BasketCreate.Failure","Basket not created or updated")) 
                : Result<BasketDTO>.ok(basket);
        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId)
        {
            var result =await  _basketRepository.DeleteBasketAsync(basketId);
            return result ? Result<bool>.ok(true) : Result<bool>.Fail(Error.Failure("BasketDelete.Failure", "Basket not deleted"));
        }

        public async Task<Result<BasketDTO>> GetBasketAsync(string basketId)
        {
            var basket =await _basketRepository.GetBasketAsync(basketId);
            return basket == null ? Result<BasketDTO>.Fail(Error.Failure("BasketGet.Failure", "Basket not found"))
                : Result<BasketDTO>.ok(_mapper.Map<BasketDTO>(basket));
        }
    }
}
