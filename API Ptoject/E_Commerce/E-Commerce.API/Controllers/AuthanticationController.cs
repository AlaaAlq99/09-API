using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
    }
}
