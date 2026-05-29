namespace SaaS3.Core.Presentation.DTOs.Auth;

public sealed record LoginRequest(string Email, string Password);

public sealed record RegisterRequest(string Name, string Email, string Password);

public sealed record TokenResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, UserInfo User);

public sealed record UserInfo(Guid Id, string Name, string Email, string Role);
