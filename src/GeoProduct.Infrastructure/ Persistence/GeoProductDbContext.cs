using GeoProduct.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoProduct.Infrastructure.Persistence;

public class GeoProductDbContext : DbContext
{
    public GeoProductDbContext(DbContextOptions<GeoProductDbContext> options)
        : base(options)
    {
    }
    //ساخت جدول ها در دیتابیس
    public DbSet<Continent> Continents => Set<Continent>();
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // اعمال خودکار همه Configurationها
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GeoProductDbContext).Assembly);
    }
}