using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using HomeLab.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace HomeLab.Api.Services;

public interface ITokenService
{
    string CreateToken(User user);
}

/// <summary>Makes the login token. The token carries the user id, name and role.</summary>
public class TokenService : ITokenService
{
    private readonly IConfiguration _config;

    public TokenService(IConfiguration config)
    {
        _config = config;
    }

    public string CreateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("sub", user.Id.ToString()),
            new Claim("name", user.FullName),
            new Claim("role", user.Role)
        };

        var minutes = int.TryParse(_config["Jwt:ExpiryMinutes"], out var m) ? m : 480;

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
