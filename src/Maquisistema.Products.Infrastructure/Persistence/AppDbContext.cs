using Maquisistema.Products.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Maquisistema.Products.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.ProductId);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(150);
            entity.Property(x => x.Description).IsRequired().HasMaxLength(500);
            entity.Property(x => x.Status).IsRequired();
            entity.Property(x => x.Stock).IsRequired();
            entity.Property(x => x.Price).HasColumnType("decimal(18,2)");
        });
    }
}