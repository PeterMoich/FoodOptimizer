using FoodOptimizer.Application.Dtos;

namespace FoodOptimizer.Application.Abstractions;

public interface IAuthService
{
    /// <summary>Returns a token, or null when the username or password is wrong.</summary>
    Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

    /// <summary>Creates a user and signs them in. Throws ConflictException if the username is taken.</summary>
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);
}
