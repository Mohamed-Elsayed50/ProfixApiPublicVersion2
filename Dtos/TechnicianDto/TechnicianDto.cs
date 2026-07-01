namespace ProfixApi.Dtos.TechnicianDto;

public class TechnicianDto
{
    public string UserId { get; set; }

    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }

    public string ProfileImage { get; set; }
    public bool IsVerified { get; set; }
    public string City { get; set; }
    public string Status { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string TechnicianTypeName { get; set; }

    public double AverageRating { get; set; }
}