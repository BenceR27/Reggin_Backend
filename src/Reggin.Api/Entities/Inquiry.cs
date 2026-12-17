namespace Reggin.Api.Entities;

/// <summary>Quote request from the import or storage page.</summary>
public class Inquiry
{
    public int Id { get; set; }
    public string Kind { get; set; } = "";
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string? Subject { get; set; }
    public string? Option { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
