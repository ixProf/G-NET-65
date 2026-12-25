using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ECommerce.Application.AppServices.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Infrastructure.Services
{
    public class TokenService : ITokenService
    {
        private readonly JwtSettings _jwtSettings;
       public TokenService(IOptions<JwtSettings> jwtOptions)
        {
            _jwtSettings = jwtOptions.Value;   
        }

        public string CreateToken(string userId, string email, string userName, IReadOnlyList<string> roles, CancellationToken ct = default)
        {

            // var token = new JwtSecurityToken(
            //     issuer: _configuration["Jwt:Issuer"],
            //     audience: _configuration["Jwt:Audience"],
            //     claims: claims,
            //     expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(_configuration["Jwt:ExpiresInMinutes"])),
            //     signingCredentials: creds
            // );
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Name, userName)
            };
            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        //    var cred = new SigningCredentials(new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)), SecurityAlgorithms.HmacSha256);
        var secKey = _jwtSettings.SecretKey;
        if (string.IsNullOrEmpty(secKey))
        {
            throw new InvalidOperationException("JWT secret key is not configured.");
            
        }
        if(secKey.Length < 32)
        {
            throw new InvalidOperationException("JWT secret key must be at least 32 characters long."); 
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
        public class JwtSettings
        {
            public string SecretKey {get; set;} = default!;
            public string Issuer {get; set;} = default!;
            public string Audience {get; set;} = default!;
            public int ExpirationMinutes {get; set;} = default;
    
    }
}