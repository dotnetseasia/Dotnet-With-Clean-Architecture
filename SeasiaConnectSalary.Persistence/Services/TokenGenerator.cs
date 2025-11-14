using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using SeasiaConnectSalary.Application.Common.Interfaces;
using SeasiaConnectSalary.Domain.Entities;

namespace SeasiaConnectSalary.Persistence.Services
{
    public class TokenGenerator : ITokenGenerator
    {
        private readonly IConfiguration _configuration;
        private static IHttpContextAccessor _httpContextAccessor;

        public TokenGenerator(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Generates JWT Token for authentication
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public (string token, DateTimeOffset expirationTime) GenerateJWTToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Name),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim(JwtRegisteredClaimNames.Jti, user.Id.ToString()),
        // Optionally include 'iat' (issued at) claim if needed
        new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
        new Claim(JwtRegisteredClaimNames.Iss, _configuration["Jwt:Issuer"]),
        new Claim(JwtRegisteredClaimNames.Aud, _configuration["Jwt:Issuer"]) // Use Jwt:Audience here
    };

            var token = new JwtSecurityToken(
                //issuer: _configuration["Jwt:Issuer"],
                //audience: _configuration["Jwt:Audience"], // Set the audience to Jwt:Audience
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:AccessTokenExpirationMinutes"])),
                signingCredentials: credentials
            );

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenString = tokenHandler.WriteToken(token);
            var expirationTime = token.ValidTo;

            return (tokenString, expirationTime);
        }

        public string GetUserId()
        {
            if (_httpContextAccessor.HttpContext?.User.Identity is not ClaimsIdentity identity)
            {
                return null;
            }

            var userId = identity.FindFirst(x => x.Type == "jti")?.Value ?? null;
            return userId;
        }

        public IEnumerable<Claim> ExtractClaims(string jwtToken)
        {
            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
            JwtSecurityToken securityToken = (JwtSecurityToken)tokenHandler.ReadJwtToken(jwtToken);
            IEnumerable<Claim> claims = securityToken.Claims;
            return claims;
        }

        public string GenerateRefreshUserToken()
        {
            var randomNumber = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}
