//درختی برای : endpoint 

namespace GeoProduct.Application.DTOs;

public class HierarchyDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<HierarchyCountryDto> Countries { get; set; } = new();
}

public class HierarchyCountryDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<HierarchyProductDto> Products { get; set; } = new();
}

public class HierarchyProductDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
}