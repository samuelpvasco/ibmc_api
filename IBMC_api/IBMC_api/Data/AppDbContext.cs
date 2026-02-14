using Microsoft.EntityFrameworkCore;
using IBMC_api.Models;

namespace IBMC_api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Events> Events { get; set; }
}