using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reggin.Api.Auth;
using Reggin.Api.Data;
using Reggin.Api.Entities;

namespace Reggin.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(AppDbContext db, TokenService tokens) : ControllerBase
{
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
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            return Unauthorized(new { error = "Invalid email or password." });

        return await IssueSession(user);
    }

    /// <summary>Exchanges a valid refresh token for a new access token. The refresh token is rotated.</summary>
    [HttpPost("refresh")]
    public async Task<ActionResult<AuthResponse>> Refresh(RefreshRequest request)
    {
        var hash = TokenService.Hash(request.RefreshToken);
        var session = await db.Sessions.Include(s => s.User).FirstOrDefaultAsync(s => s.RefreshTokenHash == hash);
        if (session is null || !session.IsActive)
            return Unauthorized(new { error = "Invalid refresh token." });

        var refresh = tokens.CreateRefreshToken();
        session.RefreshTokenHash = refresh.Hash;
        session.ExpiresAt = refresh.ExpiresAt;
        await db.SaveChangesAsync();

        var access = tokens.CreateAccessToken(session.User, session);
        return new AuthResponse(access.Token, access.ExpiresAt, refresh.Token, refresh.ExpiresAt);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest request)
    {
        var hash = TokenService.Hash(request.RefreshToken);
        var session = await db.Sessions.FirstOrDefaultAsync(s => s.RefreshTokenHash == hash);
        if (session is not null && session.RevokedAt is null)
        {
            session.RevokedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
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

        var access = tokens.CreateAccessToken(user, session);
        return new AuthResponse(access.Token, access.ExpiresAt, refresh.Token, refresh.ExpiresAt);
    }
}