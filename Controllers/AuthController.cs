

namespace ProfixApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService _authService) : ControllerBase
{

    [HttpPost("Login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginVM)
    {
        if (!ModelState.IsValid)
            return ResponseHelper.FromModelState(this, ModelState);

        var result = await _authService.LoginAsync(loginVM);

        return ResponseHelper.Success(this, result);
    }


    [HttpPost("RefreshTokens")]
    public async Task<IActionResult> RefreshTokens([FromBody] LoginTokenDto loginToken)
    {
        if (!ModelState.IsValid)
            return ResponseHelper.FromModelState(this, ModelState);

        var result = await _authService.RefreshTokens(loginToken);

        return ResponseHelper.Success(this, result);
    }


}
