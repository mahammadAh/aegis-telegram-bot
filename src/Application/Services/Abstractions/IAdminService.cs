using Application.CQRS.Queries.Policy.GetPolicySummary;

namespace Application.Services.Abstractions;

public interface IAdminService
{
    Task<bool> IsAdminAsync(long chatId);
    Task<string> GetPolicySummaryAsync();
    Task<string> GetFailedPoliciesLogAsync();
    Task<string> GetSystemStatusAsync();
} 