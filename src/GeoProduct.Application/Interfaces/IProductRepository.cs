using GeoProduct.Domain.Entities;

namespace GeoProduct.Application.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<Product?> GetByCodeAsync(string code);
    Task<List<Product>> GetByCountryIdAsync(int countryId);
    Task<bool> ExistsAsync(int id);
    Task AddAsync(Product product);
    void Update(Product product);
    void Delete(Product product);
}