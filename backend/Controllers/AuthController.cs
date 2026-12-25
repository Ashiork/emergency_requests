using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EmergencyRequests.Data;
using EmergencyRequests.Dtos;
using EmergencyRequests.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EmergencyRequests.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher _hasher;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext db, PasswordHasher hasher, IConfiguration config)
    {
        _db = db;
        _hasher = hasher;
        _config = config;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Login == request.Login);
        if (user is null || !_hasher.Verify(request.Password, user.Password))
        {
            return Unauthorized(new { title = "Неверный логин или пароль" });
        }

        var token = GenerateToken(user.Id, user.Login, user.Role!.Code);

        return Ok(new LoginResponse
        {
            Token = token,
            Login = user.Login,
            Role = user.Role!.Code,
            UserId = user.Id
        });
    }

    private string GenerateToken(int userId, string login, string role)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Name, login),
            new Claim(ClaimTypes.Role, role)
        };

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}