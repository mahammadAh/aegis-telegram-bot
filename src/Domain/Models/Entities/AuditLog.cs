using Domain.Models.Bases;

namespace Domain.Models.Entities;

public class AuditLog : BaseModel
{
    public Guid? UserId { get; set; }
    public string Action { get; set; }
    public string Details { get; set; }
    public string OldState { get; set; }
    public string NewState { get; set; }
} 