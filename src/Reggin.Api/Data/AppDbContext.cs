using Microsoft.EntityFrameworkCore;
using Reggin.Api.Entities;

namespace Reggin.Api.Data;

/// <summary>Shared model. Each database provider has its own subclass so it can keep its own migrations.</summary>
public abstract class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Car> Cars => Set<Car>();
    public DbSet<Inquiry> Inquiries => Set<Inquiry>();
    public DbSet<Listing> Listings => Set<Listing>();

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

        modelBuilder.Entity<Inquiry>(e =>
        {
            e.Property(i => i.Kind).HasMaxLength(20).IsRequired();
            e.Property(i => i.Name).HasMaxLength(150).IsRequired();
            e.Property(i => i.Phone).HasMaxLength(50).IsRequired();
            e.Property(i => i.Email).HasMaxLength(255).IsRequired();
            e.Property(i => i.Subject).HasMaxLength(200);
            e.Property(i => i.Option).HasMaxLength(100);
            e.Property(i => i.Note).HasMaxLength(2000);
        });

        modelBuilder.Entity<Listing>(e =>
        {
            e.Property(l => l.Brand).HasMaxLength(100).IsRequired();
            e.Property(l => l.Model).HasMaxLength(150).IsRequired();
            e.Property(l => l.Fuel).HasMaxLength(30).IsRequired();
            e.Property(l => l.Transmission).HasMaxLength(30).IsRequired();
            e.Property(l => l.Condition).HasMaxLength(50).IsRequired();
            e.Property(l => l.Color).HasMaxLength(50);
            e.Property(l => l.Vin).HasMaxLength(17);
            e.Property(l => l.Equipment).HasMaxLength(1000);
            e.Property(l => l.Notes).HasMaxLength(2000);
            e.Property(l => l.City).HasMaxLength(100).IsRequired();
            e.Property(l => l.FullName).HasMaxLength(150).IsRequired();
            e.Property(l => l.Phone).HasMaxLength(50).IsRequired();
            e.Property(l => l.Email).HasMaxLength(255).IsRequired();
        });

        modelBuilder.Entity<Session>(e =>
        {
            e.HasIndex(s => s.RefreshTokenHash).IsUnique();
            e.Property(s => s.RefreshTokenHash).HasMaxLength(64).IsRequired();
            e.HasOne(s => s.User).WithMany(u => u.Sessions).HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}