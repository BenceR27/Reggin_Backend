using Microsoft.EntityFrameworkCore;
using Reggin.Api.Entities;

namespace Reggin.Api.Data;

/// <summary>Dummy users for development. All use the password "Password123!".</summary>
public static class UserSeed
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync()) return;

        string[] emails = ["demo@reggin.hu", "teszt@reggin.hu"];
        string[] names = ["Demo Elek", "Teszt Anna"];
        for (var i = 0; i < emails.Length; i++)
        {
            db.Users.Add(new User
            {
                Email = emails[i],
                DisplayName = names[i],
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            });
        }
        await db.SaveChangesAsync();
    }
}