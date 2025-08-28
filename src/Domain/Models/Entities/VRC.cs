using Domain.Models.Bases;

namespace Domain.Models.Entities;

public class VRC : BaseModel
{
    public string FullName { get; set; }
    public string ManufactureDate { get; set; }
    public string VIN { get; set; }
}