namespace GeoProduct.Application.DTOs;

public class CountryDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int ContinentId { get; set; }
    public string ContinentName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
}