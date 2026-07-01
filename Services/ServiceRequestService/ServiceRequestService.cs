using Microsoft.EntityFrameworkCore;
using ProfixApi.Data;
using ProfixApi.Dtos.ServiceDto;
using ProfixApi.Enums;
using ProfixApi.Models;
using ProfixApi.Services.FileService;
using ProfixApi.Services.TechnicianMatchingService;

namespace ProfixApi.Services.ServiceRequestService;

public class ServiceRequestService(AppDbContext _db, ITechnicianMatchingService _matchingService, IFileService _fileService) : IServiceRequestService
{


    public async Task<ServiceRequestResponseDto> CreateAsync(CreateServiceRequestDto dto, string userId)
    {
        var customer = await _db.Customers
            .FirstOrDefaultAsync(x => x.UserId == userId);

        var technicianType = await _db.TechnicianTypes
            .FirstOrDefaultAsync(x => x.Id == dto.TechnicianTypeId);
        if (technicianType == null)
        {
            throw new Exception("Invalid technician type.");
        }
        var ImagePath = string.Empty;
        if (dto.Image != null)
        {
            ImagePath = await _fileService.SaveImage(dto.Image);
        }

        var request = new ServiceRequest
        {
            CustomerId = customer.Id,
            Title = dto.Title,
            Description = dto.Description,
            Longitude = dto.Longitude,
            Latitude = dto.Latitude,
            TechnicianTypeId = dto.TechnicianTypeId,
            Priority = dto.Priority,
            Status = ServiceRequestStatus.Pending,
            ImagePath = ImagePath
        };


        await _db.ServiceRequests.AddAsync(request);
        await _db.SaveChangesAsync();

        await _matchingService.AssignTechnicianAsync(request.Id);
        var RequestAfterAdding = _db.ServiceRequests.Include(x => x.Technician).ThenInclude(x => x.User)
            .FirstOrDefault(x => x.Id == request.Id);
        if (RequestAfterAdding == null)
            throw new Exception("Request not found after adding");
        return new ServiceRequestResponseDto
        {
            Id = RequestAfterAdding.Id,
            Title = RequestAfterAdding.Title,
            Description = RequestAfterAdding.Description,
            Status = RequestAfterAdding.Status.ToString(),
            TechnicianId = RequestAfterAdding.Technician.UserId,
            ScheduledDate = RequestAfterAdding.ScheduledDate,
            Priority = RequestAfterAdding.Priority,
            Image = RequestAfterAdding.ImagePath ?? ""
        };
    }

    public async Task<List<ServiceRequestResponseDto>> GetAllAsync()
    {
        var requests = await _db.ServiceRequests.Include(x => x.Technician).ThenInclude(x => x.User)
            .ToListAsync();

        return requests.Select(MapToDto).ToList();
    }

    public async Task<ServiceRequestResponseDto> GetByIdAsync(string id)
    {
        var request = await _db.ServiceRequests.Include(x => x.Technician).ThenInclude(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            throw new Exception("Request not found");

        return MapToDto(request);
    }

    public async Task<List<ServiceRequestResponseDto>> GetMyRequestsAsync(string userId)
    {
        var customer = await _db.Customers.Include(x => x.User)
            .FirstOrDefaultAsync(x => x.UserId == userId);

        if (customer == null)
            throw new Exception("Customer not found");

        var requests = await _db.ServiceRequests
            .Where(x => x.CustomerId == customer.Id).Include(x => x.Technician).ThenInclude(x => x.User)
            .ToListAsync();

        return requests.Select(MapToDto).ToList();
    }

    public async Task<string> CompleteAsync(string id)
    {
        var request = await _db.ServiceRequests
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            throw new Exception("Request not found");

        request.Status = ServiceRequestStatus.Completed;
        request.CompletedDate = DateTime.UtcNow;

        if (!string.IsNullOrEmpty(request.TechnicianId))
        {
            var technician = await _db.Technicians
                .FirstOrDefaultAsync(x => x.Id == request.TechnicianId);

            if (technician != null)
            {
                technician.Status = TechnicianStatus.Available;
                technician.CompletedRequests++;
            }
        }

        await _db.SaveChangesAsync();

        return "Request completed successfully";
    }

    public async Task<string> CancelAsync(string id)
    {
        var request = await _db.ServiceRequests
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            throw new Exception("Request not found");

        request.Status = ServiceRequestStatus.Cancelled;

        if (!string.IsNullOrEmpty(request.TechnicianId))
        {
            var technician = await _db.Technicians
                .FirstOrDefaultAsync(x => x.Id == request.TechnicianId);

            if (technician != null)
            {
                technician.Status = TechnicianStatus.Available;
            }
        }

        await _db.SaveChangesAsync();

        return "Request cancelled successfully";
    }

    public async Task<string> DeleteAsync(string id)
    {
        var request = await _db.ServiceRequests
            .FirstOrDefaultAsync(x => x.Id == id);

        if (request == null)
            throw new Exception("Request not found");

        _db.ServiceRequests.Remove(request);

        await _db.SaveChangesAsync();

        return "Request deleted successfully";
    }

    private static ServiceRequestResponseDto MapToDto(ServiceRequest request)
    {
        return new ServiceRequestResponseDto
        {
            Id = request.Id,
            Title = request.Title,
            Description = request.Description,
            Status = request.Status.ToString(),
            TechnicianId = request.Technician?.UserId,
            Image = request.ImagePath,
            Priority = request.Priority,
            ScheduledDate = request.ScheduledDate
        };
    }
}
