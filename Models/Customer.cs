using ProfixApi.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfixApi.Models;

public class Customer : BaseEntity
{
    [ForeignKey(nameof(User))]
    public string UserId { get; set; }
    public AppUser User { get; set; }

    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public ICollection<ServiceRequest> ServiceRequests { get; set; }
}
