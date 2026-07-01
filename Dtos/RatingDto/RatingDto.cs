namespace ProfixApi.Dtos.RatingDto;

public class RatingDto
{
    public int RatingValue { get; set; }
    public string? Comment { get; set; }

    public string CustomerName { get; set; }

    public DateTime CreatedAt { get; set; }
}