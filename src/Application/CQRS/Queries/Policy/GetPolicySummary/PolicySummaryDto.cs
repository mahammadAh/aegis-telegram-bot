namespace Application.CQRS.Queries.Policy.GetPolicySummary;

public class PolicySummaryDto
{
    public int TotalIssued { get; set; }
    public int TotalFailed { get; set; }
    public int TotalPending { get; set; }
    public decimal TotalRevenue { get; set; }
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
} 