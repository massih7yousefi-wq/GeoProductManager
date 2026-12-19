using GeoProduct.Application.Interfaces;
using GeoProduct.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GeoProduct.Infrastructure.Persistence.Repositories;

public class ContinentRepository : IContinentRepository
{
    private readonly GeoProductDbContext _context;

    public ContinentRepository(GeoProductDbContext context)
    {
        _context = context;
    }

    public async Task<List<Continent>> GetAllAsync()
    {
        return await _context.Continents
            .Include(c => c.Countries)
                .ThenInclude(country => country.Products)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Continent?> GetByIdAsync(int id)
    {
        return await _context.Continents
            .Include(c => c.Countries)
                .ThenInclude(country => country.Products)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Continent?> GetByCodeAsync(string code)
    {
        return await _context.Continents
            .FirstOrDefaultAsync(c => c.Code == code);
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Continents.AnyAsync(c => c.Id == id);
    }

    public async Task<bool> HasCountriesAsync(int continentId)
    {
        return await _context.Countries.AnyAsync(c => c.ContinentId == continentId);
    }

    public async Task AddAsync(Continent continent)
    {
        await _context.Continents.AddAsync(continent);
    }

    public void Update(Continent continent)
    {
        _context.Continents.Update(continent);
    }

    public void Delete(Continent continent)
    {
        _context.Continents.Remove(continent);
    }
}

//کار با جدول کشور ها در این فایل انجام میشود 