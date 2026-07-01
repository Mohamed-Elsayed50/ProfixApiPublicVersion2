namespace ProfixApi.Services.TechnicianMatchingService;

public interface ITechnicianMatchingService
{
    Task AssignTechnicianAsync(string serviceRequestId);

}
