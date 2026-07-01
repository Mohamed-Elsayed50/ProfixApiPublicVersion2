using Microsoft.EntityFrameworkCore;
using ProfixApi.Data;
using ProfixApi.Enums;

namespace ProfixApi.Services.TechnicianMatchingService;

public class TechnicianMatchingService(AppDbContext _db) : ITechnicianMatchingService
{

    public async Task AssignTechnicianAsync(string serviceRequestId)
    {
        var request = await _db.ServiceRequests
            .FirstOrDefaultAsync(x => x.Id == serviceRequestId);

        if (request == null)
            return;

        if (!request.Latitude.HasValue || !request.Longitude.HasValue)
            return;

        var technicians = await _db.Technicians
            .Where(x =>
                x.TechnicianTypeId == request.TechnicianTypeId &&
                x.Latitude.HasValue &&
                x.Longitude.HasValue)
            .ToListAsync();

        if (technicians.Count == 0)
        {
            request.Status = ServiceRequestStatus.NoTechnicianAvailable;
            await _db.SaveChangesAsync();
            return;
        }

        var nearestTechnician = technicians
            .Select(x => new
            {
                Technician = x,
                Distance = GeoHelper.CalculateDistance(
                    request.Latitude.Value,
                    request.Longitude.Value,
                    x.Latitude.Value,
                    x.Longitude.Value)
            })
            .OrderBy(x => x.Distance)
            .ThenByDescending(x => x.Technician.AverageRating)
            .ThenBy(x => x.Technician.TotalRequests)
            .FirstOrDefault();

        if (nearestTechnician == null)
        {
            request.Status = ServiceRequestStatus.NoTechnicianAvailable;

            await _db.SaveChangesAsync();

            return;
        }

        var technician = await _db.Technicians
            .FirstOrDefaultAsync(x =>
                x.Id == nearestTechnician.Technician.Id &&
                x.Status == TechnicianStatus.Available);

        if (technician == null)
            return;

        request.TechnicianId = technician.Id;
        request.Status = ServiceRequestStatus.Assigned;

        technician.Status = TechnicianStatus.Busy;
        technician.TotalRequests++;

        await _db.SaveChangesAsync();
    }
}
