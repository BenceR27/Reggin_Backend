using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace Reggin.Api.Auth;

public record GoogleProfile(string Subject, string Email, bool EmailVerified, string? Name);

/// <summary>Verifies a Google OAuth access token that was issued to our client id and reads the user's profile.</summary>
public class GoogleTokenVerifier(HttpClient http, IOptions<GoogleOptions> options)
{
    private record TokenInfo([property: JsonPropertyName("aud")] string? Aud);

    private record UserInfo(
        [property: JsonPropertyName("sub")] string? Sub,
        [property: JsonPropertyName("email")] string? Email,
        [property: JsonPropertyName("email_verified")] bool EmailVerified,
        [property: JsonPropertyName("name")] string? Name);

    public async Task<GoogleProfile?> VerifyAsync(string accessToken, CancellationToken ct = default)
    {
        // The token must have been issued for OUR client id, otherwise a token from any other app could be replayed here.
        using var infoRes = await http.GetAsync(
            $"https://oauth2.googleapis.com/tokeninfo?access_token={Uri.EscapeDataString(accessToken)}", ct);
        if (!infoRes.IsSuccessStatusCode) return null;
        var info = await infoRes.Content.ReadFromJsonAsync<TokenInfo>(ct);
        if (info?.Aud != options.Value.ClientId) return null;

        using var req = new HttpRequestMessage(HttpMethod.Get, "https://openidconnect.googleapis.com/v1/userinfo");
        req.Headers.Authorization = new("Bearer", accessToken);
        using var userRes = await http.SendAsync(req, ct);
        if (!userRes.IsSuccessStatusCode) return null;
        var user = await userRes.Content.ReadFromJsonAsync<UserInfo>(ct);
        if (user?.Sub is null || user.Email is null) return null;

        return new GoogleProfile(user.Sub, user.Email, user.EmailVerified, user.Name);
    }
}
