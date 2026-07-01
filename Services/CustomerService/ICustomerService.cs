using ProfixApi.Dtos.CustomerDto;

namespace ProfixApi.Services.CustomerService;
public interface ICustomerService
{
    Task<string> DeleteAsync(string userId);
    Task<List<CustomerDto>> GetAllAsync();
    Task<CustomerDto> GetByIdAsync(string userId);
    Task<string> RegisterAsync(RegisterCustomerDto dto);
    Task<string> UpdateAsync(string userId, UpdateCustomerDto dto);
}