using Microsoft.EntityFrameworkCore;

namespace Reggin.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
