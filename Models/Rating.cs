using ProfixApi.Shared;

namespace ProfixApi.Models;

public class Rating : BaseEntity
{
    public string ServiceRequestId { get; set; }

    public string CustomerId { get; set; }
    public string TechnicianId { get; set; }

    public int RatingValue { get; set; }

    public string? Comment { get; set; }
}