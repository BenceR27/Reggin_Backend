using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Reggin.Api.Data;

public class MySqlAppDbContext(DbContextOptions<MySqlAppDbContext> options) : AppDbContext(options);

public class PostgresAppDbContext(DbContextOptions<PostgresAppDbContext> options) : AppDbContext(options);

// Used by `dotnet ef` only, so migrations can be generated without any config or database.
public class MySqlDesignTimeFactory : IDesignTimeDbContextFactory<MySqlAppDbContext>
{
    public MySqlAppDbContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<MySqlAppDbContext>()
            .UseMySQL("Server=localhost;Database=reggin", o => o.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().Name))
            .Options);
}

public class PostgresDesignTimeFactory : IDesignTimeDbContextFactory<PostgresAppDbContext>
{
    public PostgresAppDbContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<PostgresAppDbContext>()
            .UseNpgsql("Host=localhost;Database=reggin", o => o.MigrationsAssembly(typeof(AppDbContext).Assembly.GetName().Name))
            .Options);
}