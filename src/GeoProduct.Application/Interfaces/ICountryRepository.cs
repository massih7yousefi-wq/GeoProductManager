using GeoProduct.Domain.Entities;

namespace GeoProduct.Application.Interfaces;

public interface ICountryRepository
{
    Task<List<Country>> GetAllAsync();
    Task<Country?> GetByIdAsync(int id);
    Task<Country?> GetByCodeAsync(string code);
    Task<List<Country>> GetByContinentIdAsync(int continentId);
    Task<bool> ExistsAsync(int id);
    Task<bool> HasProductsAsync(int countryId);
    Task AddAsync(Country country);
    void Update(Country country);
    void Delete(Country country);
}