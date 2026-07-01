namespace ProfixApi.Dtos.RatingDto;

public class CreateRatingDto
{
    public string ServiceRequestId { get; set; }

    public int RatingValue { get; set; }

    public string? Comment { get; set; }

}
