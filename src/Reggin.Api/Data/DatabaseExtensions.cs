using Microsoft.EntityFrameworkCore;

namespace Reggin.Api.Data;

public static class DatabaseExtensions
{
    /// <summary>
    /// Registers the database selected by Database__Provider ("mysql" or "postgres").
    /// Host, port, name and user come from config; the password only from the environment (Database__Password).
    /// </summary>
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config)
    {
        var db = config.GetSection("Database");
        var provider = (db["Provider"] ?? "mysql").ToLowerInvariant();
        var host = db["Host"];
        var port = db["Port"];
        var password = db["Password"];
        var name = db["Name"] ?? "reggin";
        var user = db["User"] ?? "reggin";
        var sslMode = db["SslMode"];

        // Hosting platforms like Render hand out one URL: postgres://user:password@host:port/name
        if (db["Url"] is { Length: > 0 } url)
        {
            var uri = new Uri(url);
            var credentials = uri.UserInfo.Split(':', 2);
            host = uri.Host;
            port = uri.IsDefaultPort ? null : uri.Port.ToString();
            user = Uri.UnescapeDataString(credentials[0]);
            password = credentials.Length > 1 ? Uri.UnescapeDataString(credentials[1]) : null;
            name = uri.AbsolutePath.Trim('/');
        }

        var dbHost = host ?? throw new InvalidOperationException("Database__Host (or Database__Url) is not set");
        var dbPassword = password ?? throw new InvalidOperationException("Database__Password (or Database__Url) is not set");

        switch (provider)
        {
            case "mysql":
                var mysql = new MySql.Data.MySqlClient.MySqlConnectionStringBuilder
                {
                    Server = dbHost,
                    Port = uint.TryParse(port, out var mysqlPort) ? mysqlPort : 3306,
                    Database = name,
                    UserID = user,
                    Password = dbPassword,
                };
                if (sslMode is not null)
                    mysql.SslMode = Enum.Parse<MySql.Data.MySqlClient.MySqlSslMode>(sslMode, ignoreCase: true);
                services.AddDbContext<MySqlAppDbContext>(o => o.UseMySQL(mysql.ConnectionString));
                services.AddScoped<AppDbContext>(sp => sp.GetRequiredService<MySqlAppDbContext>());
                break;

            case "postgres":
                var pg = new Npgsql.NpgsqlConnectionStringBuilder
                {
                    Host = dbHost,
                    Port = int.TryParse(port, out var pgPort) ? pgPort : 5432,
                    Database = name,
                    Username = user,
                    Password = dbPassword,
                };
                if (sslMode is not null)
                    pg.SslMode = Enum.Parse<Npgsql.SslMode>(sslMode, ignoreCase: true);
                services.AddDbContext<PostgresAppDbContext>(o => o.UseNpgsql(pg.ConnectionString));
                services.AddScoped<AppDbContext>(sp => sp.GetRequiredService<PostgresAppDbContext>());
                break;

            default:
                throw new InvalidOperationException($"Database__Provider must be \"mysql\" or \"postgres\", got \"{provider}\"");
        }
        return services;
    }
}