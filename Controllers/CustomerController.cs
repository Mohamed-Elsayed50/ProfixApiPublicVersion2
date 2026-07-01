using Microsoft.AspNetCore.Authorization;
using ProfixApi.Dtos.CustomerDto;
using ProfixApi.Services.CustomerService;
using System.Security.Claims;

namespace ProfixApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CustomerController(ICustomerService _customerService) : ControllerBase
{
    [HttpGet("profile")]
    [Authorize(Roles = "عميل")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        var result = await _customerService.GetByIdAsync(userId);

        return ResponseHelper.Success(this, result);
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _customerService.GetAllAsync();
        return ResponseHelper.Success(this, result);
    }

    [HttpGet("{userId}")]

    public async Task<IActionResult> GetById(string userId)
    {
        var result = await _customerService.GetByIdAsync(userId);
        return ResponseHelper.Success(this, result);
    }
    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromForm] RegisterCustomerDto model)
    {
        if (!ModelState.IsValid)
            return ResponseHelper.FromModelState(this, ModelState);

        var result = await _customerService.RegisterAsync(model);

        return ResponseHelper.Success(this, result);
    }


    [HttpPut("Update/{userId}")]
    public async Task<IActionResult> Update(string userId, [FromForm] UpdateCustomerDto model)
    {
        if (!ModelState.IsValid)
            return ResponseHelper.FromModelState(this, ModelState);

        var result = await _customerService.UpdateAsync(userId, model);

        return ResponseHelper.Success(this, result);
    }


    [HttpDelete("Delete/{userId}")]
    public async Task<IActionResult> Delete(string userId)
    {
        var result = await _customerService.DeleteAsync(userId);

        return ResponseHelper.Success(this, result);
    }
}