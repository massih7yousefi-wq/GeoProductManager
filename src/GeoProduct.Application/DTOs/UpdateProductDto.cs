namespace GeoProduct.Application.DTOs;

public class UpdateProductDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CountryId { get; set; }
}