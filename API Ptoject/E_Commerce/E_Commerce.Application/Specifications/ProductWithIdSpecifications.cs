

using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Specifications
{
    public class ProductWithIdSpecifications : BaseSpecifications<Product, int>
    {
        public ProductWithIdSpecifications(HashSet<int> productIds)
        {
            AddCondition(x => productIds.Contains(x.Id));
        }
    }
}
