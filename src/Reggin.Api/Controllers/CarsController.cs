using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Reggin.Api.Data;

namespace Reggin.Api.Controllers;

public record BadgeDto(string Text, string Color);

public record CarDto(int Id, string Image, BadgeDto? Badge, string Brand, string Model, int Year, int Km, string Fuel, int PriceHuf);

[ApiController]
[Route("cars")]
public class CarsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<CarDto>> GetAll() =>
        await db.Cars.OrderBy(c => c.Id).Select(c => new CarDto(
            c.Id, c.ImageUrl,
            c.BadgeText == null ? null : new BadgeDto(c.BadgeText, c.BadgeColor ?? "navy"),
            c.Brand, c.Model, c.Year, c.Km, c.Fuel, c.PriceHuf)).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CarDto>> Get(int id)
    {
        var c = await db.Cars.FindAsync(id);
        if (c is null) return NotFound();
        return new CarDto(c.Id, c.ImageUrl,
            c.BadgeText == null ? null : new BadgeDto(c.BadgeText, c.BadgeColor ?? "navy"),
            c.Brand, c.Model, c.Year, c.Km, c.Fuel, c.PriceHuf);
    }
}