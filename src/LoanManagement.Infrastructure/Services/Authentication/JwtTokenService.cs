using LoanManagement.Application.Abstractions;
using LoanManagement.Core.Entities;
using LoanManagement.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LoanManagement.Infrastructure.Services.Authentication;

public class JwtTokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;
    public JwtTokenService(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;
    }

    public string JwtTokenGeneration(User user, Role role)
    {
        //var key = Encoding.UTF8.GetBytes(_configuration.GetSection("Jwt")["Key"]);
        var key = Encoding.UTF8.GetBytes(_jwtSettings.Key);
        var secretKey = new SymmetricSecurityKey(key);
        var signingCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

        var tokenOptions = new JwtSecurityToken(
            issuer: "https://localhost:7113",
            audience: "https://localhost:7113",
            claims: new List<Claim>()
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, role.RoleName)
            },
            expires: DateTime.UtcNow.AddMinutes(5),
            signingCredentials: signingCredentials
            );

        return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
    }
}
