using Microsoft.EntityFrameworkCore;
using PocDotnet10.Models;

namespace PocDotnet10;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
    public virtual DbSet<Car> Cars { get; set; }
}