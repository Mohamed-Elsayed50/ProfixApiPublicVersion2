using Microsoft.AspNetCore.Authorization;
using ProfixApi.Dtos.TechnicianDto;
using ProfixApi.Services.TechnicianService;
using System.Security.Claims;

namespace ProfixApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class TechnicianController(ITechnicianService _technicianService) : ControllerBase
{
    [HttpGet("profile")]
    [Authorize(Roles = "فني")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var result = await _technicianService.GetByIdAsync(userId);

        return ResponseHelper.Success(this, result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _technicianService.GetAllAsync();
        return ResponseHelper.Success(this, result);
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetById(string userId)
    {
        var result = await _technicianService.GetByIdAsync(userId);
        return ResponseHelper.Success(this, result);
    }
    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromForm] RegisterTechnicianDto model)
    {
        if (!ModelState.IsValid)
            return ResponseHelper.FromModelState(this, ModelState);

        var result = await _technicianService.RegisterAsync(model);

        return ResponseHelper.Success(this, result);
    }

    [HttpPut("UpdateStatus/{userId}/{Status}")]
    public async Task<IActionResult> Update(string userId, bool Status)
    {
        if (!ModelState.IsValid)
            return ResponseHelper.FromModelState(this, ModelState);

        var result = await _technicianService.UpdateStatusAsync(userId, Status);

        return ResponseHelper.Success(this, result);
    }

    [HttpPut("Update/{userId}")]
    public async Task<IActionResult> Update(string userId, [FromForm] UpdateTechnicianDto model)
    {
        if (!ModelState.IsValid)
            return ResponseHelper.FromModelState(this, ModelState);

        var result = await _technicianService.UpdateAsync(userId, model);

        return ResponseHelper.Success(this, result);
    }


    [HttpDelete("Delete/{userId}")]
    public async Task<IActionResult> Delete(string userId)
    {
        var result = await _technicianService.DeleteAsync(userId);

        return ResponseHelper.Success(this, result);
    }
}