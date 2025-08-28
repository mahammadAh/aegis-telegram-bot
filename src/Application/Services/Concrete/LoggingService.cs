using Application.Services.Abstractions;
using Domain.IRepositories;
using Domain.Models.Entities;
using Microsoft.Extensions.Logging;

namespace Application.Services.Concrete;

public class LoggingService : ILoggingService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly ILogger<LoggingService> _logger;

    public LoggingService(
        IConversationRepository conversationRepository,
        IAuditLogRepository auditLogRepository,
        ILogger<LoggingService> logger)
    {
        _conversationRepository = conversationRepository;
        _auditLogRepository = auditLogRepository;
        _logger = logger;
    }

    public async Task LogConversationAsync(Guid userId, string request, string response, string model, int? tokensUsed)
    {
        try
        {
            var conversation = new Conversation
            {
                UserId = userId,
                Request = request,
                Response = response,
                Model = model,
                TokensUsed = tokensUsed
            };

            await _conversationRepository.CreateAsync(conversation);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log conversation to database for user {UserId}", userId);
        }
    }

    public async Task LogErrorAsync(Guid? userId, string errorMessage, string stackTrace, string errorType, string source)
    {
        try
        {
            _logger.LogError("Error [{ErrorType}] from {Source}: {ErrorMessage}", errorType, source, errorMessage);
            if (!string.IsNullOrEmpty(stackTrace))
            {
                _logger.LogError("StackTrace: {StackTrace}", stackTrace);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log error to Serilog");
        }
    }

    public async Task LogAuditAsync(Guid? userId, string action, string details, string oldState, string newState)
    {
        try
        {
            var auditLog = new AuditLog
            {
                UserId = userId,
                Action = action,
                Details = details,
                OldState = oldState,
                NewState = newState
            };

            await _auditLogRepository.CreateAsync(auditLog);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log audit to database for user {UserId}", userId);
        }
    }

    public async Task LogPolicyEventAsync(Guid policyId, string eventType, string eventData)
    {
        try
        {
            _logger.LogInformation("Policy Event [{EventType}] for Policy {PolicyId}: {EventData}", eventType, policyId, eventData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log policy event for policy {PolicyId}", policyId);
        }
    }
} 