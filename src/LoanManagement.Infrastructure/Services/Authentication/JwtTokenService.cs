using LoanManagement.Application.Abstractions;
using LoanManagement.Core.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LoanManagement.Infrastructure.Services.Authentication;

public class JwtTokenService : ITokenService
{
    private readonly IConfiguration _configuration; //Use IOption
    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string JwtTokenGeneration(User user, Role role)
    {
        var key = Encoding.UTF8.GetBytes(_configuration.GetSection("Jwt")["Key"]);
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
