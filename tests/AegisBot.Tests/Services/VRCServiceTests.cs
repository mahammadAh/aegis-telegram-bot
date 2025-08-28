using Application.Services.Concrete;
using Application.CQRS.Commands.CreateVRC;
using Application.CQRS.Commands.DeleteVRC;
using Application.CQRS.Commands.UpdateUser;
using Domain.Models.Entities;
using FluentAssertions;
using MediatR;
using Moq;
using Xunit;

namespace AegisBot.Tests.Services;

public class VRCServiceTests
{
    private readonly Mock<MediatR.IMediator> _mediatorMock;
    private readonly VRCService _vrcService;

    public VRCServiceTests()
    {
        _mediatorMock = new Mock<MediatR.IMediator>();
        _vrcService = new VRCService(_mediatorMock.Object);
    }

    [Fact]
    public async Task AddUserVRC_WithNewUser_CreatesVRCAndUpdatesUser()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            ChatId = 123456789L,
            VRCId = Guid.Empty
        };

        var vrc = new VRC
        {
            Id = Guid.NewGuid(),
            FullName = "Toyota Camry",
            VIN = "1HGBH41JXMN109186",
            ManufactureDate = new DateTime(2020, 1, 1).ToString()
        };

        _mediatorMock.Setup(x => x.Send(It.IsAny<CreateVRCCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(vrc.Id);
        _mediatorMock.Setup(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user.ChatId);

        // Act
        await _vrcService.AddUserVRC(user, vrc);

        // Assert
        user.VRCId.Should().Be(vrc.Id);
        _mediatorMock.Verify(x => x.Send(It.IsAny<CreateVRCCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        _mediatorMock.Verify(x => x.Send(It.IsAny<DeleteVRCCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        _mediatorMock.Verify(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddUserVRC_WithExistingVRC_DeletesOldAndCreatesNew()
    {
        // Arrange
        var oldVRCId = Guid.NewGuid();
        var user = new User
        {
            Id = Guid.NewGuid(),
            ChatId = 123456789L,
            VRCId = oldVRCId
        };

        var newVRC = new VRC
        {
            Id = Guid.NewGuid(),
            FullName = "Honda Civic",
            VIN = "2T1BURHE0JC123456",
            ManufactureDate = new DateTime(2021, 6, 15).ToString()
        };

        _mediatorMock.Setup(x => x.Send(It.IsAny<DeleteVRCCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Unit.Value);
        _mediatorMock.Setup(x => x.Send(It.IsAny<CreateVRCCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(newVRC.Id);
        _mediatorMock.Setup(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user.ChatId);

        // Act
        await _vrcService.AddUserVRC(user, newVRC);

        // Assert
        user.VRCId.Should().Be(newVRC.Id);
        _mediatorMock.Verify(x => x.Send(It.Is<DeleteVRCCommand>(cmd => cmd.VrcId == oldVRCId), It.IsAny<CancellationToken>()), Times.Once);
        _mediatorMock.Verify(x => x.Send(It.IsAny<CreateVRCCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        _mediatorMock.Verify(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }
} 