using Application.Services.Concrete;
using Application.CQRS.Queries.Policy.GetPolicySummary;
using Domain.IRepositories;
using Domain.Models.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace AegisBot.Tests.Services;

public class AdminServiceTests
{
    private readonly Mock<IAdminUserRepository> _adminUserRepositoryMock;
    private readonly Mock<IPolicyRepository> _policyRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IAuditLogRepository> _auditLogRepositoryMock;
    private readonly Mock<MediatR.IMediator> _mediatorMock;
    private readonly AdminService _adminService;

    public AdminServiceTests()
    {
        _adminUserRepositoryMock = new Mock<IAdminUserRepository>();
        _policyRepositoryMock = new Mock<IPolicyRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _auditLogRepositoryMock = new Mock<IAuditLogRepository>();
        _mediatorMock = new Mock<MediatR.IMediator>();

        _adminService = new AdminService(
            _adminUserRepositoryMock.Object,
            _policyRepositoryMock.Object,
            _userRepositoryMock.Object,
            _auditLogRepositoryMock.Object,
            _mediatorMock.Object);
    }

    [Fact]
    public async Task IsAdminAsync_WithValidAdminChatId_ReturnsTrue()
    {
        // Arrange
        var chatId = 123456789L;
        _adminUserRepositoryMock.Setup(x => x.IsAdminAsync(chatId))
            .ReturnsAsync(true);

        // Act
        var result = await _adminService.IsAdminAsync(chatId);

        // Assert
        result.Should().BeTrue();
        _adminUserRepositoryMock.Verify(x => x.IsAdminAsync(chatId), Times.Once);
    }

    [Fact]
    public async Task IsAdminAsync_WithNonAdminChatId_ReturnsFalse()
    {
        // Arrange
        var chatId = 987654321L;
        _adminUserRepositoryMock.Setup(x => x.IsAdminAsync(chatId))
            .ReturnsAsync(false);

        // Act
        var result = await _adminService.IsAdminAsync(chatId);

        // Assert
        result.Should().BeFalse();
        _adminUserRepositoryMock.Verify(x => x.IsAdminAsync(chatId), Times.Once);
    }

    [Fact]
    public async Task GetPolicySummaryAsync_WithValidData_ReturnsFormattedSummary()
    {
        // Arrange
        var summaryDto = new PolicySummaryDto
        {
            TotalIssued = 15,
            TotalFailed = 2,
            TotalPending = 1,
            TotalRevenue = 1500.00m,
            LastUpdated = DateTime.UtcNow
        };

        _mediatorMock.Setup(x => x.Send(It.IsAny<GetPolicySummaryQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(summaryDto);

        // Act
        var result = await _adminService.GetPolicySummaryAsync();

        // Assert
        result.Should().Contain("📊 **Policy Summary Report**");
        result.Should().Contain("✅ **Issued Policies:** 15");
        result.Should().Contain("❌ **Failed Policies:** 2");
        result.Should().Contain("⏳ **Pending Policies:** 1");
        result.Should().Contain("💰 **Total Revenue:** $1,500.00");
        _mediatorMock.Verify(x => x.Send(It.IsAny<GetPolicySummaryQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetFailedPoliciesLogAsync_WithFailedPolicies_ReturnsFormattedLog()
    {
        // Arrange
        var failedPolicies = new List<Policy>
        {
            new Policy
            {
                Id = Guid.NewGuid(),
                PolicyNumber = "POL-001",
                Price = 100m,
                CreatedDate = DateTime.UtcNow.AddDays(-1)
            },
            new Policy
            {
                Id = Guid.NewGuid(),
                PolicyNumber = "POL-002",
                Price = 100m,
                CreatedDate = DateTime.UtcNow.AddDays(-2)
            }
        };

        _policyRepositoryMock.Setup(x => x.GetByStatusAsync("Failed"))
            .ReturnsAsync(failedPolicies);

        // Act
        var result = await _adminService.GetFailedPoliciesLogAsync();

        // Assert
        result.Should().Contain("❌ **Failed Policies Log:**");
        result.Should().Contain("POL-001");
        result.Should().Contain("POL-002");
        result.Should().Contain("$100");
    }

    [Fact]
    public async Task GetFailedPoliciesLogAsync_WithNoFailedPolicies_ReturnsSuccessMessage()
    {
        // Arrange
        _policyRepositoryMock.Setup(x => x.GetByStatusAsync("Failed"))
            .ReturnsAsync(new List<Policy>());

        // Act
        var result = await _adminService.GetFailedPoliciesLogAsync();

        // Assert
        result.Should().Be("✅ No failed policies found.");
    }

    [Fact]
    public async Task GetSystemStatusAsync_WithValidData_ReturnsFormattedStatus()
    {
        // Arrange
        _userRepositoryMock.Setup(x => x.GetTotalUsersCountAsync()).ReturnsAsync(45);
        _policyRepositoryMock.Setup(x => x.GetTotalPoliciesIssuedAsync()).ReturnsAsync(15);
        _policyRepositoryMock.Setup(x => x.GetTotalPoliciesFailedAsync()).ReturnsAsync(2);
        _policyRepositoryMock.Setup(x => x.GetTotalPoliciesCountAsync()).ReturnsAsync(18);

        // Act
        var result = await _adminService.GetSystemStatusAsync();

        // Assert
        result.Should().Contain("🖥️ **System Status**");
        result.Should().Contain("👥 **Total Users:** 45");
        result.Should().Contain("📄 **Total Policies:** 15");
        result.Should().Contain("❌ **Failed Policies:** 2");
        result.Should().Contain("✅ **Success Rate:** 72.2%");
        result.Should().Contain("🕐 **System Time:**");
    }

    [Fact]
    public async Task GetSystemStatusAsync_WithZeroPolicies_ReturnsZeroSuccessRate()
    {
        // Arrange
        _userRepositoryMock.Setup(x => x.GetTotalUsersCountAsync()).ReturnsAsync(0);
        _policyRepositoryMock.Setup(x => x.GetTotalPoliciesIssuedAsync()).ReturnsAsync(0);
        _policyRepositoryMock.Setup(x => x.GetTotalPoliciesFailedAsync()).ReturnsAsync(0);
        _policyRepositoryMock.Setup(x => x.GetTotalPoliciesCountAsync()).ReturnsAsync(0);

        // Act
        var result = await _adminService.GetSystemStatusAsync();

        // Assert
        result.Should().Contain("✅ **Success Rate:** 0.0%");
    }
} 