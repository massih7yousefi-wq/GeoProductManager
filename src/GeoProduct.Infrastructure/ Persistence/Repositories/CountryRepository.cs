using GeoProduct.Application.Interfaces;
using GeoProduct.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoProduct.Infrastructure.Persistence.Repositories;

public class CountryRepository : ICountryRepository
{
    private readonly GeoProductDbContext _context;

    public CountryRepository(GeoProductDbContext context)
    {
        _context = context;
    }

    public async Task<List<Country>> GetAllAsync()
    {
        return await _context.Countries
            .Include(c => c.Continent)
            .Include(c => c.Products)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Country?> GetByIdAsync(int id)
    {
        return await _context.Countries
            .Include(c => c.Continent)
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Country?> GetByCodeAsync(string code)
    {
        return await _context.Countries
            .FirstOrDefaultAsync(c => c.Code == code);
    }

    public async Task<List<Country>> GetByContinentIdAsync(int continentId)
    {
        return await _context.Countries
            .Include(c => c.Continent)
            .Include(c => c.Products)
            .Where(c => c.ContinentId == continentId)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Countries.AnyAsync(c => c.Id == id);
    }

    public async Task<bool> HasProductsAsync(int countryId)
    {
        return await _context.Products.AnyAsync(p => p.CountryId == countryId);
    }

    public async Task AddAsync(Country country)
    {
        await _context.Countries.AddAsync(country);
    }

    public void Update(Country country)
    {
        _context.Countries.Update(country);
    }

    public void Delete(Country country)
    {
        _context.Countries.Remove(country);
    }
}