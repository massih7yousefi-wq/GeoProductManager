using GeoProduct.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeoProduct.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HierarchyController : ControllerBase
{
    private readonly HierarchyService _hierarchyService;

    public HierarchyController(HierarchyService hierarchyService)
    {
        _hierarchyService = hierarchyService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _hierarchyService.GetHierarchyAsync();
        return Ok(result);
    }
}