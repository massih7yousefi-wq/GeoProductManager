namespace GeoProduct.Application.DTOs;

public class ContinentDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int CountryCount { get; set; }
}
//برگرداندن به فرانت