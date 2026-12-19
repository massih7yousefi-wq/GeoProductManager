using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GeoProduct.Infrastructure.Persistence;

public class GeoProductDbContextFactory : IDesignTimeDbContextFactory<GeoProductDbContext>
{
    public GeoProductDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<GeoProductDbContext>();
        optionsBuilder.UseNpgsql("Host=127.0.0.1;Port=5432;Database=GeoProductDb;Username=postgres;Password=massih2006");

        return new GeoProductDbContext(optionsBuilder.Options);
    }
}
