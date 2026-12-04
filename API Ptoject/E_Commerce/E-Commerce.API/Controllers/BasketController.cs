using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BasketController : APIBaseController
    {
        private readonly IBasketServices _basketServices;

        public BasketController(IBasketServices basketServices)
        {
            _basketServices = basketServices;
        }
        [HttpGet("{Id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BasketDTO), StatusCodes.Status200OK)]
        public async Task<ActionResult<BasketDTO>> GetBasket(string Id)
        {
            //
            var result = await _basketServices.GetBasketAsync(Id);
            return ToActionResult(result);
        }
        [HttpPost]
        public async Task<ActionResult<BasketDTO>> CreateOrUpdateBasket(BasketDTO basket)
        {
            //
            var result = await _basketServices.CreateOrUpateBasketAsync(basket);
            return ToActionResult(result);
        }
        [HttpDelete("{Id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string Id)
        {
            //
            var result = await _basketServices.DeleteBasketAsync(Id);
            return ToActionResult(result);
        }
        
    }
}
