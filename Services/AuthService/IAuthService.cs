
namespace ProfixApi.Services.AuthService;

public interface IAuthService
{
    Task<string> GetUserIdFromToken(string token);
    Task<LoginTokenDto> LoginAsync(LoginDto model);
    Task<LoginTokenDto> RefreshTokens(LoginTokenDto model);
}