using Domain.Models.Entities;

namespace Domain.IRepositories;

public interface IPolicyRepository
{
    Task<Guid> CreateAsync(Policy policy);
    Task<Policy> GetByIdAsync(Guid id);
    Task<List<Policy>> GetByStatusAsync(string status);
    Task<int> GetTotalPoliciesIssuedAsync();
    Task<int> GetTotalPoliciesFailedAsync();
    Task<int> GetTotalPoliciesPendingAsync();
    Task<decimal> GetTotalRevenueAsync();
    Task<int> GetTotalPoliciesCountAsync();
} 