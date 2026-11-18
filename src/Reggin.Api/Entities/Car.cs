namespace Reggin.Api.Entities;

public class Car
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = "";
    public string? BadgeText { get; set; }
    public string? BadgeColor { get; set; }
    public string Brand { get; set; } = "";
    public string Model { get; set; } = "";
    public int Year { get; set; }
    public int Km { get; set; }
    public string Fuel { get; set; } = "";
    public int PriceHuf { get; set; }
}