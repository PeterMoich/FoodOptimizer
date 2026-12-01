using System.ComponentModel.DataAnnotations;

namespace FoodOptimizer.Application.Dtos;

public sealed record LoginRequest(
    [Required, StringLength(50, MinimumLength = 3)] string Username,
    [Required, StringLength(100)] string Password);

public sealed record RegisterRequest(
    [Required, StringLength(50, MinimumLength = 3)]
    [RegularExpression(@"^[A-Za-z0-9._-]+$", ErrorMessage = "Username may only contain letters, numbers, dots, dashes and underscores.")]
    string Username,
    [Required, StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    string Password);

public sealed record AuthResponse(string Token, string Username, DateTime ExpiresAtUtc);
