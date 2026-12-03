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
public class AuthController(AppDbContext db, TokenService tokens, IWebHostEnvironment env, IOptions<GoogleOptions> google) : ControllerBase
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

    /// <summary>Signs in (or registers) with a Google ID token obtained by Google Identity Services in the browser.</summary>
    [HttpPost("google")]
    public async Task<ActionResult<AuthResponse>> GoogleLogin(GoogleLoginRequest request)
    {
        if (string.IsNullOrEmpty(google.Value.ClientId))
            return StatusCode(StatusCodes.Status501NotImplemented, new { error = "Google sign-in is not configured." });

        GoogleJsonWebSignature.Payload payload;
        try
        {
            // Checks signature, expiry, issuer and that the token was issued for our client id.
            payload = await GoogleJsonWebSignature.ValidateAsync(request.Credential,
                new GoogleJsonWebSignature.ValidationSettings { Audience = [google.Value.ClientId] });
        }
        catch (InvalidJwtException)
        {
            return Unauthorized(new { error = "Invalid Google token." });
        }

        if (!payload.EmailVerified)
            return Unauthorized(new { error = "Your Google email address is not verified." });

        var email = payload.Email.Trim().ToLowerInvariant();
        var user = await db.Users.FirstOrDefaultAsync(u => u.GoogleSubject == payload.Subject)
            ?? await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null)
        {
            var name = (string.IsNullOrWhiteSpace(payload.Name) ? email.Split('@')[0] : payload.Name).Trim();
            user = new User
            {
                Email = email,
                DisplayName = name.Length > 100 ? name[..100] : name,
                GoogleSubject = payload.Subject,
            };
            db.Users.Add(user);
        }
        else if (user.GoogleSubject is null)
        {
            // Existing email/password account: link it. Safe because Google verified the email.
            user.GoogleSubject = payload.Subject;
        }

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