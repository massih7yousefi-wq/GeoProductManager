using GeoProduct.Application.Interfaces;
using GeoProduct.Infrastructure.Persistence;

namespace GeoProduct.Infrastructure;

public class UnitOfWork : IUnitOfWork
{
    private readonly GeoProductDbContext _context;

    public UnitOfWork(GeoProductDbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}