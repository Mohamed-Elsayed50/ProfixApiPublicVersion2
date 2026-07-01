using Microsoft.AspNetCore.Authorization;
using ProfixApi.Dtos.TechnicianTypeDto;
using ProfixApi.Services.TechnicianTypeService;

namespace ProfixApi.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TechnicanTypeController(ITechnicianTypeService _service) : ControllerBase
{


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();
        return ResponseHelper.Success(this, result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _service.GetByIdAsync(id);
        return ResponseHelper.Success(this, result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTechnicianTypeDto dto)
    {
        if (!ModelState.IsValid)
            return ResponseHelper.FromModelState(this, ModelState);

        var result = await _service.CreateAsync(dto);
        return ResponseHelper.Success(this, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateTechnicianTypeDto dto)
    {
        if (!ModelState.IsValid)
            return ResponseHelper.FromModelState(this, ModelState);

        var result = await _service.UpdateAsync(id, dto);
        return ResponseHelper.Success(this, result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _service.DeleteAsync(id);
        return ResponseHelper.Success(this, "Deleted successfully");
    }
}
