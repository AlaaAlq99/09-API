using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Services;
using E_Commerce.Application.Contracts;
using E_Commerce.API.Attriputes;
using Microsoft.AspNetCore.Authorization;
namespace E_Commerce.API.Controllers
{

    public class ProductsController : APIBaseController
    {
        private readonly IProductServices _productServices;

        public ProductsController(IProductServices productServices)
        {
            _productServices = productServices;
        }
        [Authorize]
        [HttpGet]
        [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [RedisCacheAttripute(50)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery]ProductQeuryParams productQeury )
        {
            //baseUrl/api/Products?BrandId=1&typeId=2   from qeury optional
            //baseUrl/api/Products/1/2   from Route mandatory

            /*
             baseUrl/api/Products
            {
                BrandId=1
                typeId=2 
            }
             from body
             */


            var result = await _productServices.GetProductsAsync(productQeury);
            return ToActionResult(result);
        }
        [HttpGet("Types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes()
        {
            var result = await _productServices.GetAllTypesAsync();
            return ToActionResult(result);
        }
        [HttpGet("Brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands()
        {
            var result = await _productServices.GetAllBrandsAsync();
            return ToActionResult(result);
        }
        [HttpGet("{Id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int Id)
        {
            var result = await _productServices.GetProductByIdAsync(Id);
            return ToActionResult(result);
        }
 
    }
}
