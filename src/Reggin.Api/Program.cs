using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Reggin.Api.Auth;
using Reggin.Api.Data;

// Load secrets from a .env file if there is one (local development). Real environment variables win.
DotNetEnv.Env.TraversePath().NoClobber().Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Host, port, name and user come from config; the password only from the environment (Database__Password).
var db = builder.Configuration.GetSection("Database");
var connectionString = new MySql.Data.MySqlClient.MySqlConnectionStringBuilder
{
    Server = db["Host"] ?? throw new InvalidOperationException("Database__Host is not set"),
    Port = uint.Parse(db["Port"] ?? "3306"),
    Database = db["Name"] ?? "reggin",
    UserID = db["User"] ?? "reggin",
    Password = db["Password"] ?? throw new InvalidOperationException("Database__Password is not set"),
}.ConnectionString;

builder.Services.AddDbContext<AppDbContext>(options => options.UseMySQL(connectionString));

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>()
    ?? throw new InvalidOperationException("Jwt section is not set");

if (jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt__Key must be set to a random secret of at least 32 characters");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwt.Issuer,
        ValidAudience = jwt.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key))
    });
builder.Services.AddAuthorization();
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddScoped<TokenService>();

builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(builder.Configuration.GetSection("Cors:Origins").Get<string[]>() ?? [])
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
    if (app.Environment.IsDevelopment())
        await UserSeed.SeedAsync(dbContext);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
