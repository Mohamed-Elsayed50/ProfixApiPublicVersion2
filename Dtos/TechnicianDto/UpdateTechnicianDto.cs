namespace ProfixApi.Dtos.TechnicianDto;

public class UpdateTechnicianDto
{
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public string? City { get; set; }
    public string? TechnicianTypeId { get; set; }

    public IFormFile? ProfileImage { get; set; }
}