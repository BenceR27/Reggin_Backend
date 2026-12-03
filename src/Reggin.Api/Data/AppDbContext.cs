using Microsoft.EntityFrameworkCore;
using Reggin.Api.Entities;

namespace Reggin.Api.Data;

/// <summary>Shared model. Each database provider has its own subclass so it can keep its own migrations.</summary>
public abstract class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Car> Cars => Set<Car>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Email).HasMaxLength(255).IsRequired();
            e.Property(u => u.PasswordHash).HasMaxLength(100);
            e.HasIndex(u => u.GoogleSubject).IsUnique();
            e.Property(u => u.GoogleSubject).HasMaxLength(64);
            e.HasIndex(u => u.GitHubId).IsUnique();
            e.Property(u => u.DisplayName).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<Car>(e =>
        {
            e.Property(c => c.ImageUrl).HasMaxLength(500).IsRequired();
            e.Property(c => c.BadgeText).HasMaxLength(50);
            e.Property(c => c.BadgeColor).HasMaxLength(20);
            e.Property(c => c.Brand).HasMaxLength(100).IsRequired();
            e.Property(c => c.Model).HasMaxLength(150).IsRequired();
            e.Property(c => c.Fuel).HasMaxLength(30).IsRequired();
            e.HasData(CarSeed.Cars);
        });

        modelBuilder.Entity<Session>(e =>
        {
            e.HasIndex(s => s.RefreshTokenHash).IsUnique();
            e.Property(s => s.RefreshTokenHash).HasMaxLength(64).IsRequired();
            e.HasOne(s => s.User).WithMany(u => u.Sessions).HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}