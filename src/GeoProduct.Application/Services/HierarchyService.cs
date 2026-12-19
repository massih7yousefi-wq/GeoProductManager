using GeoProduct.Application.Common;
using GeoProduct.Application.DTOs;
using GeoProduct.Application.Interfaces;

namespace GeoProduct.Application.Services;

public class HierarchyService
{
    private readonly IContinentRepository _continentRepository;

    public HierarchyService(IContinentRepository continentRepository)
    {
        _continentRepository = continentRepository;
    }

    public async Task<ServiceResult<List<HierarchyDto>>> GetHierarchyAsync()
    {
        var continents = await _continentRepository.GetAllAsync();

        var result = continents.Select(c => new HierarchyDto
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            Countries = c.Countries.Select(country => new HierarchyCountryDto
            {
                Id = country.Id,
                Code = country.Code,
                Name = country.Name,
                Products = country.Products.Select(p => new HierarchyProductDto
                {
                    Id = p.Id,
                    Code = p.Code,
                    Name = p.Name
                }).ToList()
            }).ToList()
        }).ToList();

        return ServiceResult<List<HierarchyDto>>.Ok(result);
    }
}