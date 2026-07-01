using ProfixApi.Enums;
using ProfixApi.Shared;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProfixApi.Models;

public class ServiceRequest : BaseEntity
{
    [ForeignKey(nameof(Customer))]
    public string CustomerId { get; set; }
    public Customer Customer { get; set; }
    [ForeignKey(nameof(Technician))]
    public string? TechnicianId { get; set; }
    public Technician? Technician { get; set; }

    public string Title { get; set; }
    public string Description { get; set; }
    [ForeignKey(nameof(TechnicianType))]
    public string? TechnicianTypeId { get; set; }
    public TechnicianType? TechnicianType { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public string Priority { get; set; }

    public DateTime? ScheduledDate { get; set; }

    public ServiceRequestStatus Status { get; set; }

    public string? ImagePath { get; set; }

    public string? AdminNotes { get; set; }

    public DateTime? ResolvedDate { get; set; }
    public DateTime? CompletedDate { get; set; }
}
