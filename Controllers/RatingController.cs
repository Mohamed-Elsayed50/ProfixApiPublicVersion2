using Microsoft.AspNetCore.Authorization;
using ProfixApi.Dtos.RatingDto;
using ProfixApi.Services.RatingService;
using System.Security.Claims;

namespace ProfixApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RatingController(IRatingService _ratingService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "عميل")]
    public async Task<IActionResult> Create([FromBody] CreateRatingDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var result = await _ratingService.CreateAsync(userId, dto);

        return ResponseHelper.Success(this, result);
    }
    [Authorize]
    [HttpGet("Technician/{technicianId}")]
    public async Task<IActionResult> GetByTechnician(string technicianId)
    {
        var result = await _ratingService.GetByTechnicianAsync(technicianId);

        return ResponseHelper.Success(this, result);
    }
}
