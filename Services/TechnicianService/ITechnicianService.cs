using ProfixApi.Dtos.TechnicianDto;

namespace ProfixApi.Services.TechnicianService;

public interface ITechnicianService
{
    Task<List<TechnicianDto>> GetAllAsync();
    Task<TechnicianDto> GetByIdAsync(string userId);
    Task<string> RegisterAsync(RegisterTechnicianDto dto);
    Task<string> UpdateAsync(string userId, UpdateTechnicianDto dto);
    Task<string> UpdateStatusAsync(string userId, bool isVerifed);
    Task<string> DeleteAsync(string userId);
}
