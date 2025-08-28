using Application.Services.Concrete;
using Domain.IRepositories;
using Domain.Models.Entities;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AegisBot.Tests.Services;

public class LoggingServiceTests
{
    private readonly Mock<IConversationRepository> _conversationRepositoryMock;
    private readonly Mock<IAuditLogRepository> _auditLogRepositoryMock;
    private readonly Mock<ILogger<LoggingService>> _loggerMock;
    private readonly LoggingService _loggingService;

    public LoggingServiceTests()
    {
        _conversationRepositoryMock = new Mock<IConversationRepository>();
        _auditLogRepositoryMock = new Mock<IAuditLogRepository>();
        _loggerMock = new Mock<ILogger<LoggingService>>();

        _loggingService = new LoggingService(
            _conversationRepositoryMock.Object,
            _auditLogRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task LogConversationAsync_WithValidData_SavesToDatabase()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = "What is car insurance?";
        var response = "Car insurance provides financial protection...";
        var model = "gpt-3.5-turbo";
        var tokensUsed = 150;

        _conversationRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Conversation>()))
            .ReturnsAsync(Guid.NewGuid());

        // Act
        await _loggingService.LogConversationAsync(userId, request, response, model, tokensUsed);

        // Assert
        _conversationRepositoryMock.Verify(x => x.CreateAsync(It.Is<Conversation>(c =>
            c.UserId == userId &&
            c.Request == request &&
            c.Response == response &&
            c.Model == model &&
            c.TokensUsed == tokensUsed)), Times.Once);
    }

    [Fact]
    public async Task LogConversationAsync_WhenDatabaseFails_LogsError()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = "Test request";
        var response = "Test response";
        var model = "gpt-3.5-turbo";
        var tokensUsed = 50;

        _conversationRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Conversation>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        await _loggingService.LogConversationAsync(userId, request, response, model, tokensUsed);

        // Assert
        _loggerMock.Verify(x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to log conversation")),
            It.IsAny<Exception>(),
            It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.Once);
    }

    [Fact]
    public async Task LogErrorAsync_WithValidData_LogsToSerilog()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var errorMessage = "Test error message";
        var stackTrace = "Test stack trace";
        var errorType = "ValidationError";
        var source = "PolicyService";

        // Act
        await _loggingService.LogErrorAsync(userId, errorMessage, stackTrace, errorType, source);

        // Assert
        _loggerMock.Verify(x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) => v.ToString().Contains(errorType) && v.ToString().Contains(source)),
            It.IsAny<Exception>(),
            It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.Once);
    }

    [Fact]
    public async Task LogErrorAsync_WithNullUserId_LogsSuccessfully()
    {
        // Arrange
        var errorMessage = "Test error message";
        var stackTrace = "Test stack trace";
        var errorType = "SystemError";
        var source = "TelegramBot";

        // Act
        await _loggingService.LogErrorAsync(null, errorMessage, stackTrace, errorType, source);

        // Assert
        _loggerMock.Verify(x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) => v.ToString().Contains(errorType)),
            It.IsAny<Exception>(),
            It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.Once);
    }

    [Fact]
    public async Task LogAuditAsync_WithValidData_SavesToDatabase()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var action = "UserStateChanged";
        var details = "User state changed from None to AwaitingPassport";
        var oldState = "None";
        var newState = "AwaitingPassport";

        _auditLogRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<AuditLog>()))
            .ReturnsAsync(Guid.NewGuid());

        // Act
        await _loggingService.LogAuditAsync(userId, action, details, oldState, newState);

        // Assert
        _auditLogRepositoryMock.Verify(x => x.CreateAsync(It.Is<AuditLog>(a =>
            a.UserId == userId &&
            a.Action == action &&
            a.Details == details &&
            a.OldState == oldState &&
            a.NewState == newState)), Times.Once);
    }

    [Fact]
    public async Task LogAuditAsync_WhenDatabaseFails_LogsError()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var action = "TestAction";
        var details = "Test details";
        var oldState = "Old";
        var newState = "New";

        _auditLogRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<AuditLog>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        await _loggingService.LogAuditAsync(userId, action, details, oldState, newState);

        // Assert
        _loggerMock.Verify(x => x.Log(
            LogLevel.Error,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to log audit")),
            It.IsAny<Exception>(),
            It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.Once);
    }

    [Fact]
    public async Task LogPolicyEventAsync_WithValidData_LogsToSerilog()
    {
        // Arrange
        var policyId = Guid.NewGuid();
        var eventType = "Issued";
        var eventData = "Policy POL-001 successfully issued";

        // Act
        await _loggingService.LogPolicyEventAsync(policyId, eventType, eventData);

        // Assert
        _loggerMock.Verify(x => x.Log(
            LogLevel.Information,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((v, t) => v.ToString().Contains(eventType) && v.ToString().Contains(policyId.ToString())),
            It.IsAny<Exception>(),
            It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.Once);
    }
} 