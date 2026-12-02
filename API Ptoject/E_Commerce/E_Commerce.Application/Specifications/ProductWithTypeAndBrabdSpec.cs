
using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Specifications
{
    public class ProductWithTypeAndBrabdSpec : BaseSpecifications<Product, int>
    {
        public ProductWithTypeAndBrabdSpec(ProductQeuryParams productQeury)
        {
            AddInclude(x => x.ProductBrand);
            AddInclude(x => x.ProductType);
            AddCondition(P => (productQeury.BrandId == null || P.ProductBrandId == productQeury.BrandId)
                           && (productQeury.TypeId == null || P.ProductTypeId == productQeury.TypeId)
                           && (string.IsNullOrEmpty(productQeury.SearchValue) || P.Name.ToLower().Contains(productQeury.SearchValue.ToLower())));


            switch (productQeury.Sort)
            {
                case ProductSortingOptions.NameAsy:
                    AddorderBy(x => x.Name);
                    break;
                case ProductSortingOptions.NameDys:
                    AddorderByDescending(x => x.Name);
                    break;
                case ProductSortingOptions.priceAsy:
                    AddorderBy(x => x.Price);
                    break;
                case ProductSortingOptions.priceDys:
                    AddorderByDescending(x => x.Price);
                    break;
                case ProductSortingOptions.None:
                    AddorderBy(x => x.Id);
                    break;
            }

            AddPagination(productQeury.PageSize, productQeury.pageIndex);
        
        }
        public ProductWithTypeAndBrabdSpec(int id)
        {
            AddInclude(x => x.ProductBrand);
            AddInclude(x => x.ProductType);
            AddCondition(x => x.Id == id);
  
        }
        public ProductWithTypeAndBrabdSpec() 
    
        {
            AddInclude(x => x.ProductBrand);
            AddInclude(x => x.ProductType);
  
        }
    }
}
