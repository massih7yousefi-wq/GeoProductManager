using GeoProduct.Application.Common;
using GeoProduct.Application.DTOs;
using GeoProduct.Application.Interfaces;
using GeoProduct.Domain.Entities;

namespace GeoProduct.Application.Services;

public class ContinentService
{
    private readonly IContinentRepository _continentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ContinentService(IContinentRepository continentRepository, IUnitOfWork unitOfWork)
    {
        _continentRepository = continentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<List<ContinentDto>>> GetAllAsync()
    {
        var continents = await _continentRepository.GetAllAsync();
        var result = continents.Select(c => new ContinentDto
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            CountryCount = c.Countries.Count
        }).ToList();

        return ServiceResult<List<ContinentDto>>.Ok(result);
    }

    public async Task<ServiceResult<ContinentDto>> GetByIdAsync(int id)
    {
        var continent = await _continentRepository.GetByIdAsync(id);
        if (continent is null)
            return ServiceResult<ContinentDto>.Fail("Continent not found.");

        return ServiceResult<ContinentDto>.Ok(new ContinentDto
        {
            Id = continent.Id,
            Code = continent.Code,
            Name = continent.Name,
            CountryCount = continent.Countries.Count
        });
    }

    public async Task<ServiceResult<ContinentDto>> CreateAsync(CreateContinentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Code) || string.IsNullOrWhiteSpace(dto.Name))
            return ServiceResult<ContinentDto>.Fail("Code and Name are required.");

        var existing = await _continentRepository.GetByCodeAsync(dto.Code);
        if (existing is not null)
            return ServiceResult<ContinentDto>.Fail($"Continent with code '{dto.Code}' already exists.");

        var continent = new Continent { Code = dto.Code, Name = dto.Name };
        await _continentRepository.AddAsync(continent);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<ContinentDto>.Ok("Continent created successfully.", new ContinentDto
        {
            Id = continent.Id,
            Code = continent.Code,
            Name = continent.Name,
            CountryCount = 0
        });
    }

    public async Task<ServiceResult<ContinentDto>> UpdateAsync(int id, UpdateContinentDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Code) || string.IsNullOrWhiteSpace(dto.Name))
            return ServiceResult<ContinentDto>.Fail("Code and Name are required.");

        var continent = await _continentRepository.GetByIdAsync(id);
        if (continent is null)
            return ServiceResult<ContinentDto>.Fail("Continent not found.");

        var existing = await _continentRepository.GetByCodeAsync(dto.Code);
        if (existing is not null && existing.Id != id)
            return ServiceResult<ContinentDto>.Fail($"Continent with code '{dto.Code}' already exists.");

        continent.Code = dto.Code;
        continent.Name = dto.Name;
        _continentRepository.Update(continent);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<ContinentDto>.Ok("Continent updated successfully.", new ContinentDto
        {
            Id = continent.Id,
            Code = continent.Code,
            Name = continent.Name,
            CountryCount = continent.Countries.Count
        });
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var continent = await _continentRepository.GetByIdAsync(id);
        if (continent is null)
            return ServiceResult<bool>.Fail("Continent not found.");

        if (await _continentRepository.HasCountriesAsync(id))
            return ServiceResult<bool>.Fail("Cannot delete continent because it has countries.");

        _continentRepository.Delete(continent);
        await _unitOfWork.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }
}