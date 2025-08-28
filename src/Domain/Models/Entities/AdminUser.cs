using Domain.Models.Bases;

namespace Domain.Models.Entities;

public class AdminUser : BaseModel
{
    public long ChatId { get; set; }
    public string Username { get; set; }
    public bool IsActive { get; set; } = true;
} 