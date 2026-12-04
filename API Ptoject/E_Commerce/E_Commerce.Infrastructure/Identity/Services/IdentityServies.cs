

using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using E_Commerce.Infrastructure.Identity.Entity;
using Microsoft.AspNetCore.Identity;

namespace E_Commerce.Infrastructure.Identity.Services
{
    public class IdentityServies : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityServies(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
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
    }
}
