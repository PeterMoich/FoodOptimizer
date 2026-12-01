using FoodOptimizer.Application.Abstractions;
using FoodOptimizer.Application.Common;
using FoodOptimizer.Application.Dtos;
using FoodOptimizer.Domain.Entities;
using FoodOptimizer.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FoodOptimizer.Infrastructure.Auth;

/// <summary>
/// Username and password sign-in. Passwords are hashed with ASP.NET Core Identity's
/// PasswordHasher (PBKDF2 with a random salt); plain passwords are never stored.
/// </summary>
public sealed class AuthService(
    AppDbContext db,
    IPasswordHasher<AppUser> hasher,
    IJwtTokenGenerator tokens,
    TimeProvider clock) : IAuthService
{
    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username.Trim();
        var user = await db.Users.SingleOrDefaultAsync(u => u.Username == username, cancellationToken);
        if (user is null)
        {
            return null;
        }

        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = hasher.HashPassword(user, request.Password);
            await db.SaveChangesAsync(cancellationToken);
        }

        return tokens.Create(user);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var username = request.Username.Trim();
        if (await db.Users.AnyAsync(u => u.Username == username, cancellationToken))
        {
            throw new ConflictException($"The username '{username}' is already taken.");
        }

        var user = new AppUser { Username = username, CreatedAtUtc = clock.GetUtcNow().UtcDateTime };
        user.PasswordHash = hasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return tokens.Create(user);
    }
}
