

namespace E_Commerce.Application.DTOs.Baskets
{
    public class BasketDTO
    {
        public string Id { get; set; } = default!;

        public ICollection<BasketItemDTO> Items { get; set; } = [];
    }
}
