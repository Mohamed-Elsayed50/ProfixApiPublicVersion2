namespace ProfixApi.Dtos.CustomerDto;

public class RegisterCustomerDto
{

    public string UserName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }

    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }


    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }


    public IFormFile? ProfileImage { get; set; }
}