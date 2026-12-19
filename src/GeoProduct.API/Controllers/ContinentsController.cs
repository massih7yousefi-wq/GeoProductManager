using GeoProduct.Application.DTOs;
using GeoProduct.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeoProduct.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContinentsController : ControllerBase
{
    private readonly ContinentService _continentService;

    public ContinentsController(ContinentService continentService)
    {
        _continentService = continentService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _continentService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _continentService.GetByIdAsync(id);
        return result.Success ? Ok(result) : NotFound(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContinentDto dto)
    {
        var result = await _continentService.CreateAsync(dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateContinentDto dto)
    {
        var result = await _continentService.UpdateAsync(id, dto);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _continentService.DeleteAsync(id);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}