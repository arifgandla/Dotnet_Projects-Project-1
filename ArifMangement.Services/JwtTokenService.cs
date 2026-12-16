using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ArifManagement.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ArifManagement.Services;

public sealed class JwtTokenService(IOptions<JwtSettings> settings) : ITokenService
{
    public (string Token, DateTime ExpiresAtUtc) CreateToken(Student student)
    {
        var options = settings.Value;
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(options.ExpiresMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, student.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, student.Email),
            new Claim(ClaimTypes.Name, student.Name)
        };
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.Key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }
}
