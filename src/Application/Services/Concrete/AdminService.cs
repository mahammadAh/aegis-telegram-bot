using Application.CQRS.Queries.Policy.GetPolicySummary;
using Application.Services.Abstractions;
using Domain.IRepositories;
using MediatR;

namespace Application.Services.Concrete;

public class AdminService : IAdminService
{
    private readonly IAdminUserRepository _adminUserRepository;
    private readonly IPolicyRepository _policyRepository;
    private readonly IUserRepository _userRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IMediator _mediator;

    public AdminService(
        IAdminUserRepository adminUserRepository,
        IPolicyRepository policyRepository,
        IUserRepository userRepository,
        IAuditLogRepository auditLogRepository,
        IMediator mediator)
    {
        _adminUserRepository = adminUserRepository;
        _policyRepository = policyRepository;
        _userRepository = userRepository;
        _auditLogRepository = auditLogRepository;
        _mediator = mediator;
    }

    public async Task<bool> IsAdminAsync(long chatId)
    {
        return await _adminUserRepository.IsAdminAsync(chatId);
    }

    public async Task<string> GetPolicySummaryAsync()
    {
        var summary = await _mediator.Send(new GetPolicySummaryQuery());
        
        return $"""
                📊 **Policy Summary Report**
                
                ✅ **Issued Policies:** {summary.TotalIssued}
                ❌ **Failed Policies:** {summary.TotalFailed}
                ⏳ **Pending Policies:** {summary.TotalPending}
                💰 **Total Revenue:** ${summary.TotalRevenue:N2}
                
                📅 **Last Updated:** {summary.LastUpdated:yyyy-MM-dd HH:mm:ss} UTC
                """;
    }

    public async Task<string> GetFailedPoliciesLogAsync()
    {
        var failedPolicies = await _policyRepository.GetByStatusAsync("Failed");
        
        if (!failedPolicies.Any())
        {
            return "✅ No failed policies found.";
        }

        var log = "❌ **Failed Policies Log:**\n\n";
        
        foreach (var policy in failedPolicies.Take(10)) 
        {
            log += $"🔸 **Policy:** {policy.PolicyNumber}\n";
            log += $"📅 **Date:** {policy.CreatedDate:yyyy-MM-dd HH:mm:ss}\n";
            log += $"💰 **Price:** ${policy.Price}\n\n";
        }

        if (failedPolicies.Count > 10)
        {
            log += $"... and {failedPolicies.Count - 10} more failed policies.";
        }

        return log;
    }

    public async Task<string> GetSystemStatusAsync()
    {
        var totalUsers = await _userRepository.GetTotalUsersCountAsync();
        var totalPolicies = await _policyRepository.GetTotalPoliciesIssuedAsync();
        var totalFailed = await _policyRepository.GetTotalPoliciesFailedAsync();
        var totalAllPolicies = await _policyRepository.GetTotalPoliciesCountAsync();
        
        var successRate = totalAllPolicies > 0 
            ? ((totalPolicies - totalFailed) * 100.0 / totalAllPolicies).ToString("F1") 
            : "0.0";
        
        return $"""
                🖥️ **System Status**

                👥 **Total Users:** {totalUsers}
                📄 **Total Policies:** {totalPolicies}
                ❌ **Failed Policies:** {totalFailed}
                ✅ **Success Rate:** {successRate}%

                🕐 **System Time:** {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC
                """;
    }
} 