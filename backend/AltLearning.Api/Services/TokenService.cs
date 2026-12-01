using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AltShop.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace AltShop.Api.Services;

public class TokenService(IConfiguration config)
{
    public string GenerateToken(User user)
    {
        var secret = config["Jwt:Secret"] ?? "AltLearningSuperSecretDevKey_ChangeInProduction_2026!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"] ?? "AltLearning.Api",
            audience: config["Jwt:Audience"] ?? "AltLearning.Web",
            claims: claims,
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
