

using System.ComponentModel.DataAnnotations;

namespace E_Commerce.Domain.Entities.Orders
{
    public class OrderAddress
    {
        [Required]
        public string City { get; set; } = default!;
        [Required]
        public string Street { get; set; } = default!;
        [Required]
        public string Country { get; set; } = default!;

        [Required]
        public string FirstName { get; set; } = default!;
        [Required]
        public string LastName { get; set; } = default!;
    }
}
