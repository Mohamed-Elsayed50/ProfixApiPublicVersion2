using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProfixApi.Data;
using ProfixApi.Enums;
using ProfixApi.Exceptions;
using ProfixApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
namespace ProfixApi.Services.AuthService;

public class AuthService(AppDbContext dbContext, UserManager<AppUser> UserManger, IConfiguration configuration) : IAuthService
{
    public async Task<LoginTokenDto> LoginAsync(LoginDto model)
    {
        try
        {
            var user = await UserManger.Users
           .FirstOrDefaultAsync(x =>
               x.UserName == model.UserName ||
               x.PhoneNumber == model.UserName ||
               x.Email == model.UserName);

            if (user == null)
                throw new UnauthorizedAccessException("Invalid Login Credentials");


            if (user.UserType == UserTypeEnum.Technician)
            {
                var isTechnicianActive = await dbContext.Technicians
                    .Where(t => t.UserId == user.Id)
                    .Select(t => t.IsVerified)
                    .FirstOrDefaultAsync();

                if (!isTechnicianActive)
                    throw new UnauthorizedAccessException("Your Account Is Under Review");
            }

            var isPasswordValid = await UserManger.CheckPasswordAsync(user, model.Password);
            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Invalid Login Credentials");

            var lockout = await UserManger.IsLockedOutAsync(user);
            if (lockout)
                throw new UnauthorizedAccessException("Invalid Login Credentials");

            var refreshExpires = int.TryParse(configuration["JWT:ExpiresRefreshToken"], out var result) ? result : 7;
            var RefreshTokens = new RefreshTokens
            {
                UserId = user.Id,
                RefreshToken = GenerateRefreshTokens(),
                ExpiresAt = DateTime.UtcNow.AddDays(refreshExpires),
                CreatedAt = DateTime.UtcNow,
                IsRevoked = false
            };


            await dbContext.RefreshTokens.AddAsync(RefreshTokens);
            await dbContext.SaveChangesAsync();

            var jwtToken = await GenerateJwtToken(user.Id);

            return new LoginTokenDto
            {
                Token = jwtToken,
                RefreshToken = RefreshTokens.RefreshToken
            };

        }
        catch
        {
            throw;
        }

    }

    public async Task<LoginTokenDto> RefreshTokens(LoginTokenDto model)
    {
        try
        {
            var userId = await GetUserIdFromToken(model.Token);

            var storedToken =
                await dbContext.RefreshTokens.Where(
                    rt => rt.RefreshToken == model.RefreshToken && rt.UserId == userId).FirstOrDefaultAsync();

            if (storedToken == null ||
                storedToken.IsRevoked ||
                storedToken.ExpiresAt < DateTime.UtcNow)
            {
                throw new UnauthorizedAccessException("Invalid Refresh Token");
            }

            storedToken.IsRevoked = true;
            dbContext.RefreshTokens.Update(storedToken);

            var refreshExpires = int.TryParse(configuration["JWT:ExpiresRefreshToken"], out var result) ? result : 7;


            var newRefresh = new RefreshTokens
            {
                UserId = userId,
                RefreshToken = GenerateRefreshTokens(),
                ExpiresAt = DateTime.UtcNow.AddDays(refreshExpires),
                CreatedAt = DateTime.UtcNow,
                IsRevoked = false
            };

            await dbContext.RefreshTokens.AddAsync(newRefresh);
            await dbContext.SaveChangesAsync();

            var newToken = await GenerateJwtToken(userId);

            return new LoginTokenDto
            {
                Token = newToken,
                RefreshToken = newRefresh.RefreshToken
            };
        }
        catch
        {
            throw;
        }

    }

    public async Task<string> GetUserIdFromToken(string token)
    {
        if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            token = token.Substring("Bearer ".Length).Trim();

        var handler = new JwtSecurityTokenHandler();
        var jwt = handler.ReadJwtToken(token);

        var userIdClaim = jwt.Claims.FirstOrDefault(c =>
            c.Type == "sub" || c.Type == ClaimTypes.NameIdentifier);

        if (userIdClaim == null)
            throw new BusinessException("User ID claim not found in token.");

        return userIdClaim.Value;
    }

    private async Task<string> GenerateJwtToken(string userId)
    {
        var user = await UserManger.Users
            .FirstOrDefaultAsync(x => x.Id == userId);

        if (user == null)
            throw new NotFoundException("User not found");

        var roles = await UserManger.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(configuration["JWT:Secret"]));

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expires =
            int.Parse(configuration["JWT:Expires"]);

        var token = new JwtSecurityToken(
            issuer: configuration["JWT:ValidIssuer"],
            audience: configuration["JWT:ValidAudience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expires),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshTokens()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }



}
