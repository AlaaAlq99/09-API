
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using System.Net.WebSockets;

namespace E_Commerce.Application.Services
{
    public class AuthanticationService : IAuthanticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;
        public AuthanticationService(IIdentityService identityService, ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }

        public async Task<Result<bool>> CheckEmailExistAsync(string email)
        {
           return await _identityService.CheckEmailExistAsync(email);
        }

        public async Task<Result<UserDto>> GetCurrentUserAsync(string email)
        {
            var userResult = await _identityService.FindingUserByEmail(email);
            var user = userResult.data;
            var roles = await _identityService.GetUserRolesAsync(user.Email);
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName, roles.data);
            return new UserDto()
            {
                Email = email,
                DisplayName = user.DisplayName,
                Token = token
            };
        }

        public async Task<Result<AddressDTO>> GetUserAddressByEmailAsync(string email)
        {
            return await  _identityService.GetUserAddressByEmailAsync(email);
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

            var user = userResult.data;
            var roles =await _identityService.GetUserRolesAsync(user.Email);
            if (!roles.IsSuccess)
            {
                return Result<UserDto>.Fail(roles.Errors);
            }
            var token =_tokenService.CreateToken(user.Id, user.Email, user.DisplayName, roles.data);
            return new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = userResult.data.DisplayName,
                Token = token
            };
        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto)
        {
            var userResult =await _identityService.createUserAsync(registerDto);
            if (!userResult.IsSuccess)
            {
                return Result<UserDto>.Fail(userResult.Errors);
            }
            var user = userResult.data;
            var roles = await _identityService.GetUserRolesAsync(user.Email);
            var token = _tokenService.CreateToken(user.Id, user.Email, user.DisplayName, roles.data);
            return Result<UserDto>.ok(new UserDto()
            {
                Email = userResult.data.Email,
                DisplayName = userResult.data.DisplayName,
                Token = token
            });
        }

        public async Task<Result<AddressDTO>> UpdateUserAddressAsync(string email, AddressDTO addressDTO)
        {
            return await _identityService.UpdateOrInsertUserAddressAsync(email, addressDTO);
            
        }
    }
}
