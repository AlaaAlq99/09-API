
using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts
{
    public interface IIdentityService
    {
        Task<Result<IdentityUserResult>> FindingUserByEmail(string email);
        Task<Result<bool>> checkPasswordAsync (string email, string password);

        Task<Result<IdentityUserResult>> createUserAsync(RegisterDto registerDto);

        Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string userEmail);

        Task<Result<bool>> CheckEmailExistAsync(string email);
        Task<Result<AddressDTO>> GetUserAddressByEmailAsync(string email);

        Task<Result<AddressDTO>> UpdateOrInsertUserAddressAsync(string email, AddressDTO addressDTO);
    }
}
