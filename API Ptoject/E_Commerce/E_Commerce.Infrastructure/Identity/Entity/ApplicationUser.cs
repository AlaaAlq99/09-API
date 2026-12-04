

using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Infrastructure.Identity.Entity
{
    public class ApplicationUser: IdentityUser
    {
        public string DisplayName { get; set; } = default!;
        public Address address { get; set; } = default!;
    }
}
