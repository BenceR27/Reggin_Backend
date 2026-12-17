using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Reggin.Api.Data;
using Reggin.Api.Entities;

namespace Reggin.Api.Controllers;

public record ListingRequest(
    [Required, MaxLength(100)] string Brand,
    [Required, MaxLength(150)] string Model,
    [Range(1900, 2100)] int Year,
    [Range(0, 5_000_000)] int Km,
    [Required, MaxLength(30)] string Fuel,
    [Required, MaxLength(30)] string Transmission,
    [Required, MaxLength(50)] string Condition,
    [MaxLength(50)] string? Color,
    [MaxLength(17)] string? Vin,
    [MaxLength(1000)] string? Equipment,
    [MaxLength(2000)] string? Notes,
    [Range(1, int.MaxValue)] int ExpectedPriceHuf,
    [Required, MaxLength(100)] string City,
    [Required, MaxLength(150)] string FullName,
    [Required, MaxLength(50)] string Phone,
    [Required, EmailAddress, MaxLength(255)] string Email);

[ApiController]
[Route("listings")]
public class ListingsController(AppDbContext db) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(ListingRequest r)
    {
        db.Listings.Add(new Listing
        {
            Brand = r.Brand, Model = r.Model, Year = r.Year, Km = r.Km, Fuel = r.Fuel,
            Transmission = r.Transmission, Condition = r.Condition, Color = r.Color, Vin = r.Vin,
            Equipment = r.Equipment, Notes = r.Notes, ExpectedPriceHuf = r.ExpectedPriceHuf,
            City = r.City, FullName = r.FullName, Phone = r.Phone, Email = r.Email,
        });
        // Placeholder photo: the sell form has no image upload yet.
        db.Cars.Add(new Car
        {
            ImageUrl = "https://images.unsplash.com/photo-1760713164476-7eb5063b3d07?w=600&h=400&fit=crop&auto=format",
            BadgeText = "Új hirdetés", BadgeColor = "navy",
            Brand = r.Brand, Model = r.Model, Year = r.Year, Km = r.Km, Fuel = r.Fuel, PriceHuf = r.ExpectedPriceHuf,
        });
        await db.SaveChangesAsync();
        return NoContent();
    }
}
