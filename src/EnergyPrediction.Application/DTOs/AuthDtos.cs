using System.ComponentModel.DataAnnotations;

namespace EnergyPrediction.Application.DTOs;

public sealed class LoginRequest
{
    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}

public sealed class RegisterUserRequest
{
    [Required, MinLength(2)]
    public string FullName { get; init; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; init; } = string.Empty;

    [RegularExpression("^(User|Admin)$")]
    public string Role { get; init; } = "User";
}

public sealed record AuthUserDto(int Id, string FullName, string Email, string Role);
public sealed record AuthResponseDto(string Token, DateTimeOffset ExpiresAtUtc, AuthUserDto User);
