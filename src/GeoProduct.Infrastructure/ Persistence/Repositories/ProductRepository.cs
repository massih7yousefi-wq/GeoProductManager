using GeoProduct.Application.Interfaces;
using GeoProduct.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoProduct.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly GeoProductDbContext _context;

    public ProductRepository(GeoProductDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.Country)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Country)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product?> GetByCodeAsync(string code)
    {
        return await _context.Products
            .FirstOrDefaultAsync(p => p.Code == code);
    }

    public async Task<List<Product>> GetByCountryIdAsync(int countryId)
    {
        return await _context.Products
            .Include(p => p.Country)
            .Where(p => p.CountryId == countryId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Products.AnyAsync(p => p.Id == id);
    }

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public void Delete(Product product)
    {
        _context.Products.Remove(product);
    }
}