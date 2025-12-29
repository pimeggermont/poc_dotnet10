using Microsoft.EntityFrameworkCore;
using PocDotnet10.Models;

namespace PocDotnet10;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    
    public virtual DbSet<Car> Cars { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Car>()
            .ComplexProperty(c => c.Windows, d => d.ToJson())
            .ComplexProperty(c => c.Wheels, d => d.ToJson())
            .ComplexProperty(c => c.Doors, d => d.ToJson())
            .ComplexProperty(c => c.Stickers, d => d.ToJson());
    }
}