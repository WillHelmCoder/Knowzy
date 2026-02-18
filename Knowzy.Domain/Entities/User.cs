namespace Knowzy.Domain.Entities;

/// <summary>
/// User entity with authentication properties.
/// Marked as partial to allow OAuth integrations (GitHub, Google, etc.) to add fields.
/// </summary>
public partial class User : TenantEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public bool IsActive { get; set; } = true;

    // Refresh token for JWT
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
}
