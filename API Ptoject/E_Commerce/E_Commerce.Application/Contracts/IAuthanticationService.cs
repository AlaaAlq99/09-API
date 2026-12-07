
using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Identity;

namespace E_Commerce.Application.Contracts
{
    public interface IAuthanticationService
    {
        Task<Result<UserDto>> LoginAsync(LoginDto loginDto);
        Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto);

        Task<Result<bool>> CheckEmailExistAsync(string email); 
        
        Task<Result<UserDto>> GetCurrentUserAsync(string email);

        Task<Result<AddressDTO>> GetUserAddressByEmailAsync(string email);
        Task<Result<AddressDTO>> UpdateUserAddressAsync(string email, AddressDTO addressDTO);
    }
}
