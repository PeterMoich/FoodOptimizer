namespace FoodOptimizer.Infrastructure.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    /// <summary>HMAC signing key. Must be at least 32 characters. Keep it in user-secrets or a vault, not in source control.</summary>
    public string Key { get; set; } = string.Empty;

    public int ExpiryMinutes { get; set; } = 120;
}

/// <summary>Optional account created on start-up so reviewers can sign in straight away (Development only).</summary>
public sealed class DemoUserOptions
{
    public const string SectionName = "DemoUser";

    public string? Username { get; set; }

    public string? Password { get; set; }
}
