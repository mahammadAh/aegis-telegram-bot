using Domain.Models.Entities;

namespace Application.Services.Abstractions;

public interface ILoggingService
{
    Task LogConversationAsync(Guid userId, string request, string response, string model, int? tokensUsed);
    Task LogErrorAsync(Guid? userId, string errorMessage, string stackTrace, string errorType, string source);
    Task LogAuditAsync(Guid? userId, string action, string details, string oldState, string newState);
    Task LogPolicyEventAsync(Guid policyId, string eventType, string eventData);
} 