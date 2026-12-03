using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Google.Apis.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Reggin.Api.Auth;
using Reggin.Api.Data;
using Reggin.Api.Entities;

namespace Reggin.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(AppDbContext db, TokenService tokens, IWebHostEnvironment env, IOptions<GoogleOptions> google, GoogleTokenVerifier googleVerifier,
    GitHubClient gitHub, IOptions<GitHubOptions> gitHubOptions) : ControllerBase
{
    private const string RefreshCookie = "reggin_refresh";

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email))
            return Conflict(new { error = "Email is already registered." });

        var user = new User
        {
            Email = email,
            DisplayName = request.DisplayName.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
        };
        db.Users.Add(user);
        return await IssueSession(user);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user?.PasswordHash is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { error = "Invalid email or password." });

        return await IssueSession(user);
    }

    /// <summary>Signs in (or registers) with a Google access token obtained in the browser.</summary>
    [HttpPost("google")]
    public async Task<ActionResult<AuthResponse>> GoogleLogin(GoogleLoginRequest request)
    {
        if (string.IsNullOrEmpty(google.Value.ClientId))
            return StatusCode(StatusCodes.Status501NotImplemented, new { error = "Google sign-in is not configured." });

        var payload = await googleVerifier.VerifyAsync(request.AccessToken, HttpContext.RequestAborted);
        if (payload is null)
            return Unauthorized(new { error = "Invalid Google token." });

        if (!payload.EmailVerified)
            return Unauthorized(new { error = "Your Google email address is not verified." });

        return await SignInExternal(payload.Email, payload.Name,
            u => u.GoogleSubject == payload.Subject, u => u.GoogleSubject = payload.Subject);
    }

    /// <summary>Signs in (or registers) with the code GitHub redirected the browser back with.</summary>
    [HttpPost("github")]
    public async Task<ActionResult<AuthResponse>> GitHubLogin(GitHubLoginRequest request)
    {
        var options = gitHubOptions.Value;
        if (string.IsNullOrEmpty(options.ClientId) || string.IsNullOrEmpty(options.ClientSecret))
            return StatusCode(StatusCodes.Status501NotImplemented, new { error = "GitHub sign-in is not configured." });

        var profile = await gitHub.GetProfileAsync(request.Code, request.RedirectUri, HttpContext.RequestAborted);
        if (profile is null)
            return Unauthorized(new { error = "GitHub sign-in failed. Make sure your GitHub account has a verified email." });

        return await SignInExternal(profile.Email, string.IsNullOrWhiteSpace(profile.Name) ? profile.Login : profile.Name,
            u => u.GitHubId == profile.Id, u => u.GitHubId = profile.Id);
    }

    /// <summary>Finds the user by provider id, else by (provider-verified) email, else creates one.</summary>
    private async Task<ActionResult<AuthResponse>> SignInExternal(
        string rawEmail, string? rawName, System.Linq.Expressions.Expression<Func<User, bool>> byProviderId, Action<User> link)
    {
        var email = rawEmail.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(byProviderId)
            ?? await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null)
        {
            var name = (string.IsNullOrWhiteSpace(rawName) ? email.Split('@')[0] : rawName).Trim();
            user = new User { Email = email, DisplayName = name.Length > 100 ? name[..100] : name };
            db.Users.Add(user);
        }
        // Existing accounts with the same verified email are linked to the provider.
        link(user);

        return await IssueSession(user);
    }

    /// <summary>Exchanges the refresh cookie for a new access token. The refresh token is rotated.</summary>
    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh()
    {
        var session = await FindSessionFromCookie();
        if (session is null || !session.IsActive)
        {
            ClearRefreshCookie();
            return Unauthorized(new { error = "Invalid refresh token." });
        }

        var refresh = tokens.CreateRefreshToken();
        session.RefreshTokenHash = refresh.Hash;
        session.ExpiresAt = refresh.ExpiresAt;
        await db.SaveChangesAsync();
        SetRefreshCookie(refresh.Token, refresh.ExpiresAt);

        var access = tokens.CreateAccessToken(session.User, session);
        return new AuthResponse(access.Token, access.ExpiresAt);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        var session = await FindSessionFromCookie();
        if (session is not null && session.RevokedAt is null)
        {
            session.RevokedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
        ClearRefreshCookie();
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserResponse>> Me()
    {
        var id = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await db.Users.FindAsync(id);
        return user is null ? Unauthorized() : new UserResponse(user.Id, user.Email, user.DisplayName);
    }

    private async Task<ActionResult<AuthResponse>> IssueSession(User user)
    {
        var refresh = tokens.CreateRefreshToken();
        var session = new Session { User = user, RefreshTokenHash = refresh.Hash, ExpiresAt = refresh.ExpiresAt };
        db.Sessions.Add(session);
        await db.SaveChangesAsync();
        SetRefreshCookie(refresh.Token, refresh.ExpiresAt);

        var access = tokens.CreateAccessToken(user, session);
        return new AuthResponse(access.Token, access.ExpiresAt);
    }

    private async Task<Session?> FindSessionFromCookie()
    {
        if (!Request.Cookies.TryGetValue(RefreshCookie, out var token) || string.IsNullOrEmpty(token))
            return null;
        var hash = TokenService.Hash(token);
        return await db.Sessions.Include(s => s.User).FirstOrDefaultAsync(s => s.RefreshTokenHash == hash);
    }

    private CookieOptions CookieSettings(DateTime? expires) => new()
    {
        HttpOnly = true,
        // Production frontend lives on a different site, so the cookie must be SameSite=None (requires HTTPS).
        Secure = !env.IsDevelopment(),
        SameSite = env.IsDevelopment() ? SameSiteMode.Lax : SameSiteMode.None,
        Path = "/auth",
        Expires = expires,
    };

    private void SetRefreshCookie(string token, DateTime expiresAt) =>
        Response.Cookies.Append(RefreshCookie, token, CookieSettings(expiresAt));

    private void ClearRefreshCookie() =>
        Response.Cookies.Delete(RefreshCookie, CookieSettings(null));
}