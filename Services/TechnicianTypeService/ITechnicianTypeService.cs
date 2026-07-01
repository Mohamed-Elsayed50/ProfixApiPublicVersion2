using ProfixApi.Dtos.TechnicianTypeDto;
using ProfixApi.Models;

namespace ProfixApi.Services.TechnicianTypeService;
public interface ITechnicianTypeService
{
    Task<TechnicianType> CreateAsync(CreateTechnicianTypeDto dto);
    Task DeleteAsync(string id);
    Task<List<TechnicianTypeDto>> GetAllAsync();
    Task<TechnicianTypeDto> GetByIdAsync(string id);
    Task<TechnicianType> UpdateAsync(string id, UpdateTechnicianTypeDto dto);
}