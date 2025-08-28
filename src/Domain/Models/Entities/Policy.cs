using Domain.Models.Bases;

namespace Domain.Models.Entities;

public class Policy : BaseModel
{
    public Guid UserId { get; set; }
    public string PolicyNumber { get; set; }
    public string Status { get; set; } // 'Issued', 'Pending', 'Failed'
    public string FilePath { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public decimal Price { get; set; }
} 