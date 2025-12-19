using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SAF.Application.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SAF.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController(IConfiguration configuration) : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        var jwtSettings = configuration.GetSection("Authentication:JwtSettings");
        var adminPassword = jwtSettings.GetValue<string>("AdminPassword");

        // Validar contra la contraseña configurada
        if (dto.Password != adminPassword)
        {
            return Unauthorized("Credenciales inválidas.");
        }

        var secretKey = jwtSettings.GetValue<string>("SecretKey");
        var issuer = jwtSettings.GetValue<string>("Issuer");
        var audience = jwtSettings.GetValue<string>("Audience");
        var durationInMinutes = jwtSettings.GetValue<int>("DurationInMinutes");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, dto.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Name, dto.Username),
            new Claim("role", "Admin") // Rol simulado
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(durationInMinutes),
            signingCredentials: creds
        );

        return Ok(new LoginResponseDto
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpirationMinutes = durationInMinutes
        });
    }
}
