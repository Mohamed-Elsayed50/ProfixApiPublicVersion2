using ProfixApi.Shared;

namespace ProfixApi.Models;

public class TechnicianType : BaseEntity
{
    public string Name { get; set; }
    public ICollection<Technician> Technicians { get; set; }
}
