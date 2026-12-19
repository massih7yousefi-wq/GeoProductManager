namespace GeoProduct.Application.DTOs;

public class CreateCountryDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int ContinentId { get; set; }
}