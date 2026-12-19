namespace GeoProduct.Domain.Entities;

public class Continent
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    //  هر قاره چند کشور دارد
    public ICollection<Country> Countries { get; set; } = new List<Country>();
}