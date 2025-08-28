using Domain.Models.Bases;

namespace Domain.Models.Entities;

public class Conversation : BaseModel
{
    public Guid UserId { get; set; }
    public string Request { get; set; }
    public string Response { get; set; }
    public string Model { get; set; }
    public int? TokensUsed { get; set; }
} 