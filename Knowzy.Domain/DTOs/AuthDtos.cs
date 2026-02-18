namespace Knowzy.Domain.DTOs;

public record LoginRequest(string Email, string Password);

public record RegisterRequest(string Email, string Password);

public record AuthResponse(
    bool Success,
    string? Token = null,
    string? RefreshToken = null,
    DateTime? Expiration = null,
    string? Message = null,
    UserInfo? User = null
);

public record UserInfo(
    Guid Id,
    string Email,
    string Role,
    Guid TenantId,
    string TenantName
);

public record RefreshTokenRequest(string Token, string RefreshToken);

public record ForgotPasswordRequest(string Email);

public record ResetPasswordRequest(string Email, string Token, string NewPassword);
