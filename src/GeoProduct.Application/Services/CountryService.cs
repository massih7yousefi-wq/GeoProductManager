using GeoProduct.Application.Common;
using GeoProduct.Application.DTOs;
using GeoProduct.Application.Interfaces;
using GeoProduct.Domain.Entities;

namespace GeoProduct.Application.Services;

public class CountryService
{
    private readonly ICountryRepository _countryRepository;
    private readonly IContinentRepository _continentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CountryService(
        ICountryRepository countryRepository,
        IContinentRepository continentRepository,
        IUnitOfWork unitOfWork)
    {
        _countryRepository = countryRepository;
        _continentRepository = continentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<List<CountryDto>>> GetAllAsync()
    {
        var countries = await _countryRepository.GetAllAsync();
        var result = countries.Select(c => new CountryDto
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            ContinentId = c.ContinentId,
            ContinentName = c.Continent?.Name ?? string.Empty,
            ProductCount = c.Products.Count
        }).ToList();

        return ServiceResult<List<CountryDto>>.Ok(result);
    }

    public async Task<ServiceResult<List<CountryDto>>> GetByContinentIdAsync(int continentId)
    {
        var countries = await _countryRepository.GetByContinentIdAsync(continentId);
        var result = countries.Select(c => new CountryDto
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            ContinentId = c.ContinentId,
            ContinentName = c.Continent?.Name ?? string.Empty,
            ProductCount = c.Products.Count
        }).ToList();

        return ServiceResult<List<CountryDto>>.Ok(result);
    }

    public async Task<ServiceResult<CountryDto>> GetByIdAsync(int id)
    {
        var country = await _countryRepository.GetByIdAsync(id);
        if (country is null)
            return ServiceResult<CountryDto>.Fail("Country not found.");

        return ServiceResult<CountryDto>.Ok(new CountryDto
        {
            Id = country.Id,
            Code = country.Code,
            Name = country.Name,
            ContinentId = country.ContinentId,
            ContinentName = country.Continent?.Name ?? string.Empty,
            ProductCount = country.Products.Count
        });
    }

    public async Task<ServiceResult<CountryDto>> CreateAsync(CreateCountryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Code) || string.IsNullOrWhiteSpace(dto.Name))
            return ServiceResult<CountryDto>.Fail("Code and Name are required.");

        var continent = await _continentRepository.GetByIdAsync(dto.ContinentId);
        if (continent is null)
            return ServiceResult<CountryDto>.Fail("Continent not found.");

        var existing = await _countryRepository.GetByCodeAsync(dto.Code);
        if (existing is not null)
            return ServiceResult<CountryDto>.Fail($"Country with code '{dto.Code}' already exists.");

        var country = new Country { Code = dto.Code, Name = dto.Name, ContinentId = dto.ContinentId };
        await _countryRepository.AddAsync(country);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<CountryDto>.Ok("Country created successfully.", new CountryDto
        {
            Id = country.Id,
            Code = country.Code,
            Name = country.Name,
            ContinentId = country.ContinentId,
            ContinentName = continent.Name,
            ProductCount = 0
        });
    }

    public async Task<ServiceResult<CountryDto>> UpdateAsync(int id, UpdateCountryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Code) || string.IsNullOrWhiteSpace(dto.Name))
            return ServiceResult<CountryDto>.Fail("Code and Name are required.");

        var country = await _countryRepository.GetByIdAsync(id);
        if (country is null)
            return ServiceResult<CountryDto>.Fail("Country not found.");

        var continent = await _continentRepository.GetByIdAsync(dto.ContinentId);
        if (continent is null)
            return ServiceResult<CountryDto>.Fail("Continent not found.");

        var existing = await _countryRepository.GetByCodeAsync(dto.Code);
        if (existing is not null && existing.Id != id)
            return ServiceResult<CountryDto>.Fail($"Country with code '{dto.Code}' already exists.");

        country.Code = dto.Code;
        country.Name = dto.Name;
        country.ContinentId = dto.ContinentId;
        _countryRepository.Update(country);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<CountryDto>.Ok("Country updated successfully.", new CountryDto
        {
            Id = country.Id,
            Code = country.Code,
            Name = country.Name,
            ContinentId = country.ContinentId,
            ContinentName = continent.Name,
            ProductCount = country.Products.Count
        });
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var country = await _countryRepository.GetByIdAsync(id);
        if (country is null)
            return ServiceResult<bool>.Fail("Country not found.");

        if (await _countryRepository.HasProductsAsync(id))
            return ServiceResult<bool>.Fail("Cannot delete country because it has products.");

        _countryRepository.Delete(country);
        await _unitOfWork.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }
}