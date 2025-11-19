using Microsoft.AspNetCore.Mvc;
using Services;
using Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Controllers;
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _users;
    private readonly IConfiguration _config;
    public AuthController(IUserService users, IConfiguration config) { _users = users; _config = config; }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _users.ValidateUserAsync(dto.UsernameOrEmail, dto.Password);
        if (user == null || user.IsBlocked) return Unauthorized();

        var jwt = _config.GetSection("Jwt");
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role?.Name ?? "FamilyMember")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"] ?? "key"));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.Parse(jwt["ExpiresMinutes"] ?? "120")),
            signingCredentials: creds
        );

        return Ok(new { token = new JwtSecurityTokenHandler().WriteToken(token) });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var user = await _users.CreateUserAsync(dto.UserName, dto.Email, dto.Password, dto.RoleId);
        return Ok(new { user.Id, user.UserName, user.Email });
    }
}

public record LoginDto(string UsernameOrEmail, string Password);
public record RegisterDto(string UserName, string Email, string Password, int RoleId);
