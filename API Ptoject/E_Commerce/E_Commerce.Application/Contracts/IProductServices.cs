using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Common;

namespace E_Commerce.Application.Contracts
{
    public interface IProductServices
    {
        Task<Result<PaginatedResult<ProductDto>>> GetProductsAsync(ProductQeuryParams productQeury);
        Task<Result<ProductDto>> GetProductByIdAsync(int Id);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync();
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync();
    }
}
