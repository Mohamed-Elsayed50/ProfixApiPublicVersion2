namespace ProfixApi.Dtos.ServiceDto;

public class ServiceRequestResponseDto
{
    public string Id { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public string Status { get; set; }

    public string? TechnicianId { get; set; }

    public string? Image { get; set; }

    public string? Priority { get; set; }

    public DateTime? ScheduledDate { get; set; }
}
