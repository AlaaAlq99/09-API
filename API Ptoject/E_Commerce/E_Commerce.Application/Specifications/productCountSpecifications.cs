
using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Specifications
{
    public class productCountSpecifications : BaseSpecifications<Product, int>
    {
        public productCountSpecifications(ProductQeuryParams productQeury)
        {
            AddCondition(P => (productQeury.BrandId == null || P.ProductBrandId == productQeury.BrandId)
                           && (productQeury.TypeId == null || P.ProductTypeId == productQeury.TypeId)
                           && (string.IsNullOrEmpty(productQeury.SearchValue) || P.Name.ToLower().Contains(productQeury.SearchValue.ToLower())));

        

        }
    }
}
