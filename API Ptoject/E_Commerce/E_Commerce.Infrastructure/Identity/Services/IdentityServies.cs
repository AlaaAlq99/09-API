

using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Infrastructure.Identity.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Identity.Services
{
    public class IdentityServies : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityServies(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Result<bool>> CheckEmailExistAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email) is not null;
        }

        public async Task<Result<bool>> checkPasswordAsync(string email, string password)
        {
           var user =await  _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Result<bool>.Fail(Error.NotFound("User not found", $"User with email {email} not found"));
            }
            return await _userManager.CheckPasswordAsync(user, password);
            
        }

        public async Task<Result<IdentityUserResult>> createUserAsync(RegisterDto registerDto)
        {
           var user = new ApplicationUser()
           {
               DisplayName = registerDto.DisplayName,
               Email = registerDto.Email,
               PhoneNumber = registerDto.PhoneNumber,
               UserName = registerDto.UserName
           };
            var result =await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => new Error(e.Code,e.Description,ErrorType.Confilct)).ToList();
                return Result<IdentityUserResult>.Fail(errors);
            }
            return Result<IdentityUserResult>.ok(new IdentityUserResult(user.Id, user.Email, user.UserName, user.DisplayName));
        }

        public async Task<Result<IdentityUserResult>> FindingUserByEmail(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                return Result<IdentityUserResult>.Fail(Error.NotFound("User not found", $"User with email {email} not found"));
            }
            return Result<IdentityUserResult>.ok(new IdentityUserResult(user.Id, user.Email, user.UserName,user.DisplayName));
        }

        public async Task<Result<AddressDTO>> GetUserAddressByEmailAsync(string email)
        {
            var user = await _userManager.Users.Include(x => x.address).FirstOrDefaultAsync(x => x.Email == email);
            if (user.address == null)
            {
                return Result<AddressDTO>.Fail(Error.NotFound("User not found", $"User with email {email} not found"));
            }
           var address = user.address;
           return new AddressDTO()
            {
                City = address.City,
                Street = address.Street,
                Country = address.Country,
                FirstName = address.FirstName,
               LastName = address.LastName

           };
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string userEmail)
        {
            var user = await _userManager.FindByEmailAsync(userEmail);
            if (user == null)
            {
                return Result<IReadOnlyList<string>>.Fail(Error.NotFound("User not found", $"User with email {userEmail} not found"));
            }
            var roles = await _userManager.GetRolesAsync(user);
            return roles.ToList();
        }

        public async Task<Result<AddressDTO>> UpdateOrInsertUserAddressAsync(string email, AddressDTO addressDTO)
        {
            var user = await _userManager.Users.Include(x => x.address).FirstOrDefaultAsync(x => x.Email == email);
            if (user?.address == null)
            {
               user.address = new Address()
               {
                   City = addressDTO.City,
                   Street = addressDTO.Street,
                   Country = addressDTO.Country,
                   FirstName = addressDTO.FirstName,
                   LastName = addressDTO.LastName
               };
            }
            else
            {
                user.address.City = addressDTO.City;
                user.address.Street = addressDTO.Street;
                user.address.Country = addressDTO.Country;
                user.address.FirstName = addressDTO.FirstName;
                user.address.LastName = addressDTO.LastName;
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded) return addressDTO;
            else
            {
                return Result<AddressDTO>.Fail(Error.Failure("Failed to update or insert user address", string.Join(';', result.Errors.Select(e => e.Description))));
            }
        }
    }
}
