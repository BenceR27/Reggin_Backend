namespace Reggin.Api.Entities;

/// <summary>Car submitted through the sell page. Awaiting review, so it is not part of Cars yet.</summary>
public class Listing
{
    public int Id { get; set; }
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public int Km { get; set; }
    public string Fuel { get; set; } = "";
    public string Transmission { get; set; } = "";
    public string Condition { get; set; } = "";
    public string? Color { get; set; }
    public string? Vin { get; set; }
    public string? Equipment { get; set; }
    public string? Notes { get; set; }
    public int? ExpectedPriceHuf { get; set; }
    public string City { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
