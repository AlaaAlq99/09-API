
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using System.Net.WebSockets;

namespace E_Commerce.Application.Services
{
    public class AuthanticationService : IAuthanticationService
    {
        private readonly IIdentityService _identityService;
        public AuthanticationService(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto)
        {
            var userResult =await _identityService.FindingUserByEmail(loginDto.Email);
            if(!userResult.IsSuccess)
            {
                return Result<UserDto>.Fail(userResult.Errors);
            }
            var passwordResult =await _identityService.checkPasswordAsync(loginDto.Email, loginDto.Password);
            if (!passwordResult.IsSuccess)
            {
                return Result<UserDto>.Fail(passwordResult.Errors);
            }
            if(!passwordResult.data)
            {
                return Result<UserDto>.Fail(Error.UnAuthorized("Invalid password or email"));
            }

            return new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = userResult.data.DisplayName,
                Token = "Token"
            };
        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto)
        {
            var userResult =await _identityService.createUserAsync(registerDto);
            if (!userResult.IsSuccess)
            {
                return Result<UserDto>.Fail(userResult.Errors);
            }
            return Result<UserDto>.ok(new UserDto()
            {
                Email = userResult.data.Email,
                DisplayName = userResult.data.DisplayName,
                Token = "Token"
            });
        }
    }
}
