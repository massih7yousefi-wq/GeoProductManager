using GeoProduct.Domain.Entities;

namespace GeoProduct.Application.Interfaces;

public interface IContinentRepository
{
    Task<List<Continent>> GetAllAsync();
    Task<Continent?> GetByIdAsync(int id);
    Task<Continent?> GetByCodeAsync(string code);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasCountriesAsync(int continentId);
    Task AddAsync(Continent continent);
    void Update(Continent continent);
    void Delete(Continent continent);
}