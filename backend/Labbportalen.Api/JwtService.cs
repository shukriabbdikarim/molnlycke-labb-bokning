using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Labbportalen.Application;
using Microsoft.IdentityModel.Tokens;

namespace Labbportalen.Api;

public record JwtSettings(byte[] Key, string Issuer, string Audience);

public record LoginResponse(
    string Token, UserInfo User, DateTime ExpiresAtUtc);

public class JwtService(JwtSettings settings)
{
    public LoginResponse CreateToken(UserInfo user)
    {
        var expires = DateTime.UtcNow.AddMinutes(30);

        var claims = new[]
        {
            new Claim("sub", user.Id.ToString()),
            new Claim("name", user.Name),
            new Claim("role", user.Role),
            new Claim("jti", Guid.NewGuid().ToString())
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(settings.Key),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: settings.Issuer,
            audience: settings.Audience,
            claims: claims,
            expires: expires,
            signingCredentials: credentials);

        return new LoginResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            user,
            expires);
    }
}
