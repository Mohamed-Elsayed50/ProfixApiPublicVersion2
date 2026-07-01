using Microsoft.AspNetCore.Authorization;
using ProfixApi.Dtos.ServiceDto;
using ProfixApi.Services.ServiceRequestService;
using System.Security.Claims;

namespace ProfixApi.Controllers;
[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ServiceRequestController(IServiceRequestService _serviceRequestService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateServiceRequestDto dto)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var result = await _serviceRequestService.CreateAsync(dto, userId);

        return Ok(result);
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _serviceRequestService.GetAllAsync();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _serviceRequestService.GetByIdAsync(id);

        return Ok(result);
    }

    [HttpGet("MyRequests")]
    public async Task<IActionResult> GetMyRequests()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var result = await _serviceRequestService.GetMyRequestsAsync(userId);

        return Ok(result);
    }

    [HttpPut("Complete/{id}")]
    public async Task<IActionResult> Complete(string id)
    {
        var result = await _serviceRequestService.CompleteAsync(id);

        return Ok(result);
    }

    [HttpPut("Cancel/{id}")]
    public async Task<IActionResult> Cancel(string id)
    {
        var result = await _serviceRequestService.CancelAsync(id);

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _serviceRequestService.DeleteAsync(id);

        return Ok(result);
    }
}
