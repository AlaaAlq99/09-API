using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.API.Controllers
{

    public class AuthanticationController : APIBaseController
    {
        private readonly IAuthanticationService _authanticationService;
        public AuthanticationController(IAuthanticationService authanticationService)
        {
            _authanticationService = authanticationService;
        }

        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {

            return ToActionResult(await _authanticationService.LoginAsync(loginDto));
        }


        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            return ToActionResult(await _authanticationService.RegisterAsync(registerDto));
        }

        [HttpGet("emailexist")]
        public async Task<ActionResult<bool>>  checkEmail([FromQuery]string Email)
        {
            return ToActionResult(await _authanticationService.CheckEmailExistAsync(Email));
        }
        [Authorize]
        [HttpGet("currentuser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            
            return ToActionResult(await _authanticationService.GetCurrentUserAsync(GetEmailFromClaimsPrinciple()));
        }

        [Authorize]
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDTO>> GetCurrentUserAddress()
        {

            return ToActionResult(await _authanticationService.GetUserAddressByEmailAsync(GetEmailFromClaimsPrinciple()));
        }
        [Authorize]
        [HttpPut("Address")]
        public async Task<ActionResult<AddressDTO>> UpdateCurrentUserAddress([FromBody] AddressDTO addressDTO)
        {

            return ToActionResult(await _authanticationService.UpdateUserAddressAsync(GetEmailFromClaimsPrinciple(), addressDTO));
        }
    }
}
