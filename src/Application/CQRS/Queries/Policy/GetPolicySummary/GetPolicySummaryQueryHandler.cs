using Application.CQRS.Queries.Policy.GetPolicySummary;
using Domain.IRepositories;
using MediatR;

namespace Application.CQRS.Queries.Policy.GetPolicySummary;

public class GetPolicySummaryQueryHandler : IRequestHandler<GetPolicySummaryQuery, PolicySummaryDto>
{
    private readonly IPolicyRepository _policyRepository;

    public GetPolicySummaryQueryHandler(IPolicyRepository policyRepository)
    {
        _policyRepository = policyRepository;
    }

    public async Task<PolicySummaryDto> Handle(GetPolicySummaryQuery request, CancellationToken cancellationToken)
    {
        var totalIssued = await _policyRepository.GetTotalPoliciesIssuedAsync();
        var totalFailed = await _policyRepository.GetTotalPoliciesFailedAsync();
        var totalPending = await _policyRepository.GetTotalPoliciesPendingAsync();
        var totalRevenue = await _policyRepository.GetTotalRevenueAsync();
        
        return new PolicySummaryDto
        {
            TotalIssued = totalIssued,
            TotalFailed = totalFailed,
            TotalPending = totalPending,
            TotalRevenue = totalRevenue,
            LastUpdated = DateTime.UtcNow
        };
    }
} 