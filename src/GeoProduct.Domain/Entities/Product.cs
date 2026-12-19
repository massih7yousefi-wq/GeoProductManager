namespace GeoProduct.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    // Foreign Key به Country
    public int CountryId { get; set; }

    // Navigation property به والد
    public Country Country { get; set; } = null!;
}