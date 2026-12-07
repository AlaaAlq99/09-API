

using E_Commerce.Application.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace E_Commerce.Infrastructure.Identity.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _JwtOptions;
        public TokenService(IOptions<JwtSettings> jwtOptions)
        {
            _JwtOptions = jwtOptions.Value;
        }



        public string CreateToken(string userId, string email, string userName, IReadOnlyList<string> roles)
        {
            //1-claims
            var claims = new List<Claim>
            {

                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, userName),
            };
            //2-add roles claims
            claims.AddRange(roles.Select(roles => new Claim(ClaimTypes.Role, roles)));


            //4- signing credentials
            var SecKey = _JwtOptions.SecretKey;
            if(string.IsNullOrEmpty(SecKey))
            {
                throw new Exception("JWT Secret Key is not configured.");
            }
            if(SecKey.Length < 32)
            {
                throw new Exception("JWT Secret Key must be at least 32 characters long.");
            }
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SecKey));

            var credential = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            //5-generate token

            var token = new JwtSecurityToken(
                issuer: _JwtOptions.Issuer,
                audience: _JwtOptions.Audience,
                claims : claims,
                expires: DateTime.UtcNow.AddMinutes(_JwtOptions.ExpirationInMinutes),
                signingCredentials: credential

                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
    public class JwtSettings
    {
        public string SecretKey { get; set; } = default!;
        public string Issuer { get; set; } = default!;
        public string Audience { get; set; } = default!;
        public int ExpirationInMinutes { get; set; }
    }

}
