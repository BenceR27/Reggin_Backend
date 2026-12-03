using System.ComponentModel.DataAnnotations;

namespace Reggin.Api.Auth;

public record RegisterRequest(
    [Required, EmailAddress, MaxLength(255)] string Email,
    [Required, MinLength(8), MaxLength(72)] string Password,
    [Required, MaxLength(100)] string DisplayName);

public record LoginRequest([Required] string Email, [Required] string Password);

public record GoogleLoginRequest([Required] string AccessToken);

public record GitHubLoginRequest([Required] string Code, [Required] string RedirectUri);

public record AuthResponse(string AccessToken, DateTime AccessTokenExpiresAt);

public record UserResponse(Guid Id, string Email, string DisplayName);