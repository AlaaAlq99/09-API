
namespace E_Commerce.Application.Common
{
    public class IdentityUserResult
    {
        public IdentityUserResult(string id, string email, string userName, string displayName)
        {
            Id = id;
            DisplayName = displayName;
            Email = email;
            UserName = userName;
        }

        public string Id { get; set; } = default!;

        public string DisplayName { get; set; } = default!;
        public string Email { get; set; } = default!;

        public string UserName { get; set; } = default!;
    }
}
