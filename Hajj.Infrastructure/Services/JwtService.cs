using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Hajj.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Hajj.Infrastructure.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(Guid userId, string email, string role, Guid? groupId = null)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Email, email),
            new(ClaimTypes.Role, role)
        };

        if (groupId.HasValue)
        {
            claims.Add(new Claim("groupId", groupId.Value.ToString()));
        }

        return CreateToken(claims);
    }

    public string GeneratePilgrimToken(Guid pilgrimId, string displayId)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, pilgrimId.ToString()),
            new(ClaimTypes.Name, displayId),
            new(ClaimTypes.Role, "Pilgrim")
        };

        return CreateToken(claims);
    }

    private string CreateToken(IEnumerable<Claim> claims)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddDays(30), // Long-lived for pilgrims
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
