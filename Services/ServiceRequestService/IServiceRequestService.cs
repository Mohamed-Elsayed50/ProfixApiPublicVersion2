using ProfixApi.Dtos.ServiceDto;

namespace ProfixApi.Services.ServiceRequestService;

public interface IServiceRequestService
{
    Task<ServiceRequestResponseDto> CreateAsync(CreateServiceRequestDto dto, string userId);
    Task<List<ServiceRequestResponseDto>> GetAllAsync();

    Task<ServiceRequestResponseDto> GetByIdAsync(string id);

    Task<List<ServiceRequestResponseDto>> GetMyRequestsAsync(string userId);

    Task<string> DeleteAsync(string id);

    Task<string> CompleteAsync(string id);

    Task<string> CancelAsync(string id);
}