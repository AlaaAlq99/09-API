

using E_Commerce.Domain.Entities.Common;

namespace E_Commerce.Domain.Entities
{
    public class Product: BaseEntity<int>
    {
        public string Name { set; get; } = default!;
        public string Description { set; get; } = default!;
        public string PictureUrl { set; get; } = default!;
        public decimal Price { set; get; } 

        public ProductBrand ProductBrand { set; get; } = default!;
        public int ProductBrandId { set; get; }
        public ProductType ProductType { set; get; } = default!;
        public int ProductTypeId { set; get; }

    }
}
