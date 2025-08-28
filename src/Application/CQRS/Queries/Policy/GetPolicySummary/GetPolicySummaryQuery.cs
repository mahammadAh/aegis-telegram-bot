using MediatR;

namespace Application.CQRS.Queries.Policy.GetPolicySummary;

public record GetPolicySummaryQuery : IRequest<PolicySummaryDto>; 