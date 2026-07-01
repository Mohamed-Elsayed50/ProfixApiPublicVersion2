using System.ComponentModel.DataAnnotations;

namespace ProfixApi.Dtos.TechnicianDto;

public class RegisterTechnicianDto
{
    [Required]
    public string UserName { get; set; }
    [Required]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }
    [Required]

    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    [Required]
    public double Latitude { get; set; }
    [Required]
    public double Longitude { get; set; }
    [Required]
    public string TechnicianTypeId { get; set; }
    public string City { get; set; }

    public IFormFile? ProfileImage { get; set; }
}