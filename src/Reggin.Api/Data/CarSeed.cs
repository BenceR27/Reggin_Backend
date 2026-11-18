using Reggin.Api.Entities;

namespace Reggin.Api.Data;

/// <summary>Dummy cars so the frontend has something to show.</summary>
public static class CarSeed
{
    public static Car[] Cars =>
    [
            new Car { Id = 1, ImageUrl = "https://images.unsplash.com/photo-1760713164476-7eb5063b3d07?w=600&h=400&fit=crop&auto=format", BadgeText = "Kiemelt", BadgeColor = "green", Brand = "BMW", Model = "5-ös sorozat 520d", Year = 2021, Km = 48200, Fuel = "Dízel", PriceHuf = 12900000 },
            new Car { Id = 2, ImageUrl = "https://images.unsplash.com/photo-1763933356125-69476dc6eb5d?w=600&h=400&fit=crop&auto=format", BadgeText = "Új hirdetés", BadgeColor = "navy", Brand = "Mercedes-Benz", Model = "C 200 AMG Line", Year = 2020, Km = 62500, Fuel = "Benzin", PriceHuf = 11500000 },
            new Car { Id = 3, ImageUrl = "https://images.unsplash.com/photo-1770172505111-9310d8f13bea?w=600&h=400&fit=crop&auto=format", BadgeText = null, BadgeColor = null, Brand = "Audi", Model = "A6 40 TDI S tronic", Year = 2022, Km = 31000, Fuel = "Dízel", PriceHuf = 14200000 },
            new Car { Id = 4, ImageUrl = "https://images.unsplash.com/photo-1692406069831-0bb7ea297645?w=600&h=400&fit=crop&auto=format", BadgeText = "Ár csökkent", BadgeColor = "orange", Brand = "Volkswagen", Model = "Passat 2.0 TDI Business", Year = 2021, Km = 55800, Fuel = "Dízel", PriceHuf = 8800000 },
            new Car { Id = 5, ImageUrl = "https://images.unsplash.com/photo-1762026846208-946fe48e96e1?w=600&h=400&fit=crop&auto=format", BadgeText = "Kiemelt", BadgeColor = "green", Brand = "Toyota", Model = "RAV4 2.5 Hybrid AWD", Year = 2023, Km = 18400, Fuel = "Hibrid", PriceHuf = 16500000 },
            new Car { Id = 6, ImageUrl = "https://images.unsplash.com/photo-1643142314913-0cf633d9bbb5?w=600&h=400&fit=crop&auto=format", BadgeText = null, BadgeColor = null, Brand = "Skoda", Model = "Octavia 2.0 TDI Scout", Year = 2020, Km = 78300, Fuel = "Dízel", PriceHuf = 7000000 },
            new Car { Id = 7, ImageUrl = "https://images.unsplash.com/photo-1760713164476-7eb5063b3d07?w=600&h=400&fit=crop&auto=format", BadgeText = null, BadgeColor = null, Brand = "BMW", Model = "320i M Sport", Year = 2019, Km = 89400, Fuel = "Benzin", PriceHuf = 9400000 },
            new Car { Id = 8, ImageUrl = "https://images.unsplash.com/photo-1770172505111-9310d8f13bea?w=600&h=400&fit=crop&auto=format", BadgeText = "Új hirdetés", BadgeColor = "navy", Brand = "Audi", Model = "Q5 45 TFSI quattro", Year = 2021, Km = 44100, Fuel = "Benzin", PriceHuf = 15800000 },
            new Car { Id = 9, ImageUrl = "https://images.unsplash.com/photo-1762026846208-946fe48e96e1?w=600&h=400&fit=crop&auto=format", BadgeText = null, BadgeColor = null, Brand = "Toyota", Model = "Corolla 1.8 Hybrid", Year = 2022, Km = 27600, Fuel = "Hibrid", PriceHuf = 7900000 },
            new Car { Id = 10, ImageUrl = "https://images.unsplash.com/photo-1692406069831-0bb7ea297645?w=600&h=400&fit=crop&auto=format", BadgeText = "Kiemelt", BadgeColor = "green", Brand = "Tesla", Model = "Model 3 Long Range", Year = 2022, Km = 35200, Fuel = "Elektromos", PriceHuf = 17900000 },
            new Car { Id = 11, ImageUrl = "https://images.unsplash.com/photo-1643142314913-0cf633d9bbb5?w=600&h=400&fit=crop&auto=format", BadgeText = "Ár csökkent", BadgeColor = "orange", Brand = "Skoda", Model = "Superb 2.0 TSI L&K", Year = 2019, Km = 96700, Fuel = "Benzin", PriceHuf = 6200000 },
            new Car { Id = 12, ImageUrl = "https://images.unsplash.com/photo-1763933356125-69476dc6eb5d?w=600&h=400&fit=crop&auto=format", BadgeText = null, BadgeColor = null, Brand = "Volvo", Model = "XC60 B4 Momentum", Year = 2021, Km = 52900, Fuel = "Dízel", PriceHuf = 13300000 },
    ];
}
