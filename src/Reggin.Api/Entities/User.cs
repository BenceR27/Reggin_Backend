namespace Reggin.Api.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = "";
    /// <summary>Null for accounts that only sign in with Google.</summary>
    public string? PasswordHash { get; set; }
    /// <summary>Google account id (the "sub" claim), set for accounts linked to Google.</summary>
    public string? GoogleSubject { get; set; }
    public string DisplayName { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Session> Sessions { get; set; } = [];
}