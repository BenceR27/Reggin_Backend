using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace Reggin.Api.Auth;

public record GitHubProfile(long Id, string Email, string? Name, string Login);

/// <summary>Completes the GitHub OAuth code flow: code -> access token -> profile with a verified email.</summary>
public class GitHubClient(HttpClient http, IOptions<GitHubOptions> options)
{
    private record TokenResponse([property: JsonPropertyName("access_token")] string? AccessToken);
    private record UserResponse(
        [property: JsonPropertyName("id")] long Id,
        [property: JsonPropertyName("login")] string Login,
        [property: JsonPropertyName("name")] string? Name);
    private record EmailResponse(
        [property: JsonPropertyName("email")] string Email,
        [property: JsonPropertyName("primary")] bool Primary,
        [property: JsonPropertyName("verified")] bool Verified);

    public async Task<GitHubProfile?> GetProfileAsync(string code, string redirectUri, CancellationToken ct = default)
    {
        var o = options.Value;

        using var tokenReq = new HttpRequestMessage(HttpMethod.Post, "https://github.com/login/oauth/access_token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = o.ClientId,
                ["client_secret"] = o.ClientSecret,
                ["code"] = code,
                ["redirect_uri"] = redirectUri,
            }),
        };
        tokenReq.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        using var tokenRes = await http.SendAsync(tokenReq, ct);
        if (!tokenRes.IsSuccessStatusCode) return null;
        var token = (await tokenRes.Content.ReadFromJsonAsync<TokenResponse>(ct))?.AccessToken;
        if (string.IsNullOrEmpty(token)) return null;

        var user = await GetAsync<UserResponse>("https://api.github.com/user", token, ct);
        var emails = await GetAsync<EmailResponse[]>("https://api.github.com/user/emails", token, ct);
        var email = emails?.FirstOrDefault(e => e is { Primary: true, Verified: true })
            ?? emails?.FirstOrDefault(e => e.Verified);
        if (user is null || email is null) return null;

        return new GitHubProfile(user.Id, email.Email, user.Name, user.Login);
    }

    private async Task<T?> GetAsync<T>(string url, string token, CancellationToken ct)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        req.Headers.Authorization = new("Bearer", token);
        req.Headers.UserAgent.Add(new ProductInfoHeaderValue("Reggin", "1.0"));
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github+json"));
        using var res = await http.SendAsync(req, ct);
        return res.IsSuccessStatusCode ? await res.Content.ReadFromJsonAsync<T>(ct) : default;
    }
}
