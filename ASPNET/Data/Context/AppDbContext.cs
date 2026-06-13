using Microsoft.EntityFrameworkCore;
using ASPNET.Models;

public class AppDbContext : DbContext
{

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    public DbSet<Car> Cars { get; set; }
}