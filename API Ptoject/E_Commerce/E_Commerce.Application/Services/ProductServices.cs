using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
namespace E_Commerce.Application.Services
{
    public class ProductServices : IProductServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _Mapper;

        public ProductServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _Mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync()
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand,int>().GetAllAsync();
            var data = _Mapper.Map<IReadOnlyList<BrandDto>>(brands);
            return Result<IReadOnlyList<BrandDto>>.ok(data);
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync()
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            var data = _Mapper.Map<IReadOnlyList<TypeDto>>(types);
            return Result<IReadOnlyList<TypeDto>>.ok(data);
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int Id)
        {
            var spec = new ProductWithTypeAndBrabdSpec(Id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec);
            if (product == null) return Result<ProductDto>.Fail(Error.NotFound("Product notFound ",$"Product with this {Id} not Found"));
           
            return _Mapper.Map<ProductDto>(product);
        }

        public async Task<Result<PaginatedResult<ProductDto>>> GetProductsAsync(ProductQeuryParams productQeury)
        {
            var spec = new ProductWithTypeAndBrabdSpec(productQeury);
            var specCount = new productCountSpecifications(productQeury);
            
            var count = await _unitOfWork.GetRepository<Product, int>().CountAsync(specCount);
            var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(spec);
            var data = _Mapper.Map<IReadOnlyList<ProductDto>>(products);
            var result = new PaginatedResult<ProductDto>(productQeury.pageIndex, productQeury.PageSize, count, data);
            return Result<PaginatedResult<ProductDto>>.ok(result);
        }
    }
}
