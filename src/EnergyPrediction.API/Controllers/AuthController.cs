using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using EnergyPrediction.Application.DTOs;
using EnergyPrediction.Domain.Entities;
using EnergyPrediction.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EnergyPrediction.API.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(EnergyPredictionDbContext db, IConfiguration configuration) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.ApplicationUsers.SingleOrDefaultAsync(x => x.Email == email && x.IsActive, cancellationToken);
        if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(CreateResponse(user));
    }

    [Authorize]
    [HttpPost("register")]
    public async Task<ActionResult<AuthUserDto>> Register(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.ApplicationUsers.AnyAsync(x => x.Email == email, cancellationToken))
            return Conflict(new { message = "A user with this email already exists." });

        var user = new ApplicationUser
        {
            FullName = request.FullName.Trim(),
            Email = email,
            PasswordHash = HashPassword(request.Password),
            Role = request.Role,
            IsActive = true
        };
        db.ApplicationUsers.Add(user);
        await db.SaveChangesAsync(cancellationToken);
        return Ok(new AuthUserDto(user.Id, user.FullName, user.Email, user.Role));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<AuthUserDto>> Me(CancellationToken cancellationToken)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await db.ApplicationUsers.FindAsync([userId], cancellationToken);
        return user is null || !user.IsActive
            ? Unauthorized()
            : Ok(new AuthUserDto(user.Id, user.FullName, user.Email, user.Role));
    }

    private AuthResponseDto CreateResponse(ApplicationUser user)
    {
        var key = configuration["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key is missing.");
        var issuer = configuration["Jwt:Issuer"] ?? "EnergyPrediction";
        var audience = configuration["Jwt:Audience"] ?? "EnergyPredictionClient";
        var expires = DateTime.UtcNow.AddHours(8);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role)
        };
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(issuer, audience, claims,
            expires: expires, signingCredentials: credentials);
        var jwt = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthResponseDto(jwt, new DateTimeOffset(expires, TimeSpan.Zero),
            new AuthUserDto(user.Id, user.FullName, user.Email, user.Role));
    }

    private static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, 32);
        return $"{Convert.ToHexString(salt)}.{Convert.ToHexString(hash)}";
    }

    private static bool VerifyPassword(string password, string storedHash)
    {
        var parts = storedHash.Split('.', 2);
        if (parts.Length != 2) return false;
        try
        {
            var salt = Convert.FromHexString(parts[0]);
            var expected = Convert.FromHexString(parts[1]);
            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100_000, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        }
        catch
        {
            return false;
        }
    }
}
