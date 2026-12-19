using GeoProduct.Application.Common;
using GeoProduct.Application.DTOs;
using GeoProduct.Application.Interfaces;
using GeoProduct.Domain.Entities;

namespace GeoProduct.Application.Services;

public class ProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICountryRepository _countryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(
        IProductRepository productRepository,
        ICountryRepository countryRepository,
        IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _countryRepository = countryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<List<ProductDto>>> GetAllAsync()
    {
        var products = await _productRepository.GetAllAsync();
        var result = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Code = p.Code,
            Name = p.Name,
            CountryId = p.CountryId,
            CountryName = p.Country?.Name ?? string.Empty
        }).ToList();

        return ServiceResult<List<ProductDto>>.Ok(result);
    }

    public async Task<ServiceResult<List<ProductDto>>> GetByCountryIdAsync(int countryId)
    {
        var products = await _productRepository.GetByCountryIdAsync(countryId);
        var result = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Code = p.Code,
            Name = p.Name,
            CountryId = p.CountryId,
            CountryName = p.Country?.Name ?? string.Empty
        }).ToList();

        return ServiceResult<List<ProductDto>>.Ok(result);
    }

    public async Task<ServiceResult<ProductDto>> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
            return ServiceResult<ProductDto>.Fail("Product not found.");

        return ServiceResult<ProductDto>.Ok(new ProductDto
        {
            Id = product.Id,
            Code = product.Code,
            Name = product.Name,
            CountryId = product.CountryId,
            CountryName = product.Country?.Name ?? string.Empty
        });
    }

    public async Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Code) || string.IsNullOrWhiteSpace(dto.Name))
            return ServiceResult<ProductDto>.Fail("Code and Name are required.");

        var country = await _countryRepository.GetByIdAsync(dto.CountryId);
        if (country is null)
            return ServiceResult<ProductDto>.Fail("Country not found.");

        var existing = await _productRepository.GetByCodeAsync(dto.Code);
        if (existing is not null)
            return ServiceResult<ProductDto>.Fail($"Product with code '{dto.Code}' already exists.");

        var product = new Product { Code = dto.Code, Name = dto.Name, CountryId = dto.CountryId };
        await _productRepository.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<ProductDto>.Ok("Product created successfully.", new ProductDto
        {
            Id = product.Id,
            Code = product.Code,
            Name = product.Name,
            CountryId = product.CountryId,
            CountryName = country.Name
        });
    }

    public async Task<ServiceResult<ProductDto>> UpdateAsync(int id, UpdateProductDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Code) || string.IsNullOrWhiteSpace(dto.Name))
            return ServiceResult<ProductDto>.Fail("Code and Name are required.");

        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
            return ServiceResult<ProductDto>.Fail("Product not found.");

        var country = await _countryRepository.GetByIdAsync(dto.CountryId);
        if (country is null)
            return ServiceResult<ProductDto>.Fail("Country not found.");

        var existing = await _productRepository.GetByCodeAsync(dto.Code);
        if (existing is not null && existing.Id != id)
            return ServiceResult<ProductDto>.Fail($"Product with code '{dto.Code}' already exists.");

        product.Code = dto.Code;
        product.Name = dto.Name;
        product.CountryId = dto.CountryId;
        _productRepository.Update(product);
        await _unitOfWork.SaveChangesAsync();

        return ServiceResult<ProductDto>.Ok("Product updated successfully.", new ProductDto
        {
            Id = product.Id,
            Code = product.Code,
            Name = product.Name,
            CountryId = product.CountryId,
            CountryName = country.Name
        });
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product is null)
            return ServiceResult<bool>.Fail("Product not found.");

        _productRepository.Delete(product);
        await _unitOfWork.SaveChangesAsync();
        return ServiceResult<bool>.Ok(true);
    }
}