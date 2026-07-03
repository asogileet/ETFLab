using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EtfLab.Identity.Services;

public class JwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string GenerateToken(Guid userId, string username)
    {
        var key = _configuration["Jwt:Key"] ?? "dev-secret-key-change-me";
        var issuer = _configuration["Jwt:Issuer"] ?? "EtfLab";
        var audience = _configuration["Jwt:Audience"] ?? "EtfLab.Client";

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, username),
            new("uid", userId.ToString()),
            new(ClaimTypes.Name, username)
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
