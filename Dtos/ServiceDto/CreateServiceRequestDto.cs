namespace ProfixApi.Dtos.ServiceDto;

public class CreateServiceRequestDto
{
    public string Title { get; set; }

    public string Description { get; set; }

    public string TechnicianTypeId { get; set; }

    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string Priority { get; set; }

    public DateTime? ScheduledDate { get; set; }

    public IFormFile? Image { get; set; }
}