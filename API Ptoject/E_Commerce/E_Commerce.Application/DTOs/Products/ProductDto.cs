

namespace E_Commerce.Application.DTOs.Products
{
    public class ProductDto
    {
        public int Id { set; get; }
        public string Name { set; get; } = default!;
        public string Describtion { set; get; } = default!;
        public string PictureUrl { set; get; } = default!;
        public decimal Price { set; get; }
        public string ProductBrand { set; get; } = default!;
        public string ProductType { set; get; } = default!;
    }
}
