using Application.Services.Concrete;
using Application.CQRS.Commands.CreatePolicy;
using Application.CQRS.Queries.GetPassportByGuid;
using Application.CQRS.Queries.GetVRCByGuid;
using Application.Services.Abstractions;
using Domain.Models.Entities;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace AegisBot.Tests.Services;

public class PolicyServiceTests
{
    private readonly Mock<MediatR.IMediator> _mediatorMock;
    private readonly Mock<IPdfService> _pdfServiceMock;
    private readonly Mock<IAiChatService> _aiChatServiceMock;
    private readonly Mock<ILoggingService> _loggingServiceMock;
    private readonly Mock<ILogger<PolicyService>> _loggerMock;
    private readonly PolicyService _policyService;

    public PolicyServiceTests()
    {
        _mediatorMock = new Mock<MediatR.IMediator>();
        _pdfServiceMock = new Mock<IPdfService>();
        _aiChatServiceMock = new Mock<IAiChatService>();
        _loggingServiceMock = new Mock<ILoggingService>();
        _loggerMock = new Mock<ILogger<PolicyService>>();

        _policyService = new PolicyService(
            _mediatorMock.Object,
            _pdfServiceMock.Object,
            _aiChatServiceMock.Object,
            _loggingServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GeneratePdfAsync_WithValidData_ReturnsPdfBytes()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            ChatId = 123456789L,
            PassportId = Guid.NewGuid(),
            VRCId = Guid.NewGuid()
        };

        var passport = new Passport
        {
            Id = user.PassportId,
            GivenNames = "John",
            Surname = "Doe",
            DateOfBirth = new DateTime(1990, 1, 1).ToString(),
            IdNumber = "123456789"
        };

        var vrc = new VRC
        {
            Id = user.VRCId,
            FullName = "Toyota Camry",
            VIN = "1HGBH41JXMN109186",
            ManufactureDate = new DateTime(2020, 1, 1).ToString()
        };

        var policyText = "This is a sample policy text";
        var pdfBytes = new byte[] { 1, 2, 3, 4, 5 };
        var pdfPath = "/path/to/policy.pdf";
        var policyId = Guid.NewGuid();

        _mediatorMock.Setup(x => x.Send(It.IsAny<GetPassportByGuidQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(passport);
        _mediatorMock.Setup(x => x.Send(It.IsAny<GetVRCByGuidQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(vrc);
        _aiChatServiceMock.Setup(x => x.GeneratePolicyTextAsync(passport, vrc))
            .ReturnsAsync(policyText);
        _pdfServiceMock.Setup(x => x.GeneratePolicyAsync(policyText))
            .ReturnsAsync(pdfBytes);
        _pdfServiceMock.Setup(x => x.SavePolicyPdfAsync(user.ChatId, pdfBytes))
            .ReturnsAsync(pdfPath);
        _mediatorMock.Setup(x => x.Send(It.IsAny<CreatePolicyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(policyId);
        _mediatorMock.Setup(x => x.Send(It.IsAny<Application.CQRS.Commands.UpdateUser.UpdateUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user.ChatId);

        // Act
        var result = await _policyService.GeneratePdfAsync(user);

        // Assert
        result.Should().BeEquivalentTo(pdfBytes);
        _mediatorMock.Verify(x => x.Send(It.IsAny<GetPassportByGuidQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        _mediatorMock.Verify(x => x.Send(It.IsAny<GetVRCByGuidQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        _aiChatServiceMock.Verify(x => x.GeneratePolicyTextAsync(passport, vrc), Times.Once);
        _pdfServiceMock.Verify(x => x.GeneratePolicyAsync(policyText), Times.Once);
        _pdfServiceMock.Verify(x => x.SavePolicyPdfAsync(user.ChatId, pdfBytes), Times.Once);
        _mediatorMock.Verify(x => x.Send(It.IsAny<CreatePolicyCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        _loggingServiceMock.Verify(x => x.LogPolicyEventAsync(policyId, "Issued", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task GeneratePdfAsync_WhenPdfGenerationFails_CreatesFailedPolicyRecord()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            ChatId = 123456789L,
            PassportId = Guid.NewGuid(),
            VRCId = Guid.NewGuid()
        };

        var passport = new Passport
        {
            Id = user.PassportId,
            GivenNames = "John",
            Surname = "Doe"
        };

        var vrc = new VRC
        {
            Id = user.VRCId,
            FullName = "Toyota Camry"
        };

        var policyId = Guid.NewGuid();

        _mediatorMock.Setup(x => x.Send(It.IsAny<GetPassportByGuidQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(passport);
        _mediatorMock.Setup(x => x.Send(It.IsAny<GetVRCByGuidQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(vrc);
        _aiChatServiceMock.Setup(x => x.GeneratePolicyTextAsync(passport, vrc))
            .ReturnsAsync("Policy text");
        _pdfServiceMock.Setup(x => x.GeneratePolicyAsync(It.IsAny<string>()))
            .ThrowsAsync(new Exception("PDF generation failed"));
        _mediatorMock.Setup(x => x.Send(It.IsAny<CreatePolicyCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(policyId);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _policyService.GeneratePdfAsync(user));

        // Verify failed policy was created
        _mediatorMock.Verify(x => x.Send(It.Is<CreatePolicyCommand>(cmd => 
            cmd.Policy.Status == "Failed" && 
            cmd.Policy.FilePath == null), It.IsAny<CancellationToken>()), Times.Once);
        _loggingServiceMock.Verify(x => x.LogPolicyEventAsync(policyId, "Failed", It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task GeneratePdfAsync_WhenLoggingFails_StillThrowsOriginalException()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            ChatId = 123456789L,
            PassportId = Guid.NewGuid(),
            VRCId = Guid.NewGuid()
        };

        var passport = new Passport { Id = user.PassportId };
        var vrc = new VRC { Id = user.VRCId };

        _mediatorMock.Setup(x => x.Send(It.IsAny<GetPassportByGuidQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(passport);
        _mediatorMock.Setup(x => x.Send(It.IsAny<GetVRCByGuidQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(vrc);
        _aiChatServiceMock.Setup(x => x.GeneratePolicyTextAsync(passport, vrc))
            .ReturnsAsync("Policy text");
        _pdfServiceMock.Setup(x => x.GeneratePolicyAsync(It.IsAny<string>()))
            .ThrowsAsync(new Exception("PDF generation failed"));
        _mediatorMock.Setup(x => x.Send(It.IsAny<CreatePolicyCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(() => _policyService.GeneratePdfAsync(user));
        exception.Message.Should().Be("PDF generation failed");
    }
} 