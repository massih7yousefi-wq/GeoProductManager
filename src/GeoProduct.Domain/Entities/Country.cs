namespace GeoProduct.Domain.Entities;

public class Country
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    // Foreign Key به Continent
    public int ContinentId { get; set; }

    // Navigation property به والد
    public Continent Continent { get; set; } = null!;

    // Navigation property: هر کشور چند محصول دارد
    public ICollection<Product> Products { get; set; } = new List<Product>();
}