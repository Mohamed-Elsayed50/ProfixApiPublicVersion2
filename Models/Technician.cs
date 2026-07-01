using ProfixApi.Enums;
using ProfixApi.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfixApi.Models;

public class Technician : BaseEntity
{
    [ForeignKey(nameof(User))]
    public string UserId { get; set; }
    public AppUser User { get; set; }
    [ForeignKey(nameof(TechnicianType))]
    public string TechnicianTypeId { get; set; }
    public TechnicianType TechnicianType { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string City { get; set; }

    public bool IsVerified { get; set; } = false;
    public TechnicianStatus Status { get; set; } = TechnicianStatus.Available;
    public double AverageRating { get; set; }
    public int TotalRequests { get; set; }
    public int CompletedRequests { get; set; }
}
