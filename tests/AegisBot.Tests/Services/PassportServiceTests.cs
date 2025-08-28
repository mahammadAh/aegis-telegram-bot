using Application.Services.Concrete;
using Application.CQRS.Commands.CreatePassport;
using Application.CQRS.Commands.DeletePassport;
using Application.CQRS.Commands.UpdateUser;
using Domain.Models.Entities;
using FluentAssertions;
using MediatR;
using Moq;
using Xunit;

namespace AegisBot.Tests.Services;

public class PassportServiceTests
{
    private readonly Mock<MediatR.IMediator> _mediatorMock;
    private readonly PassportService _passportService;

    public PassportServiceTests()
    {
        _mediatorMock = new Mock<MediatR.IMediator>();
        _passportService = new PassportService(_mediatorMock.Object);
    }

    [Fact]
    public async Task AddUserPassport_WithNewUser_CreatesPassportAndUpdatesUser()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            ChatId = 123456789L,
            PassportId = Guid.Empty
        };

        var passport = new Passport
        {
            Id = Guid.NewGuid(),
            GivenNames = "John",
            Surname = "Doe",
            DateOfBirth = new DateTime(1990, 1, 1).ToString(),
            IdNumber = "123456789"
        };

        _mediatorMock.Setup(x => x.Send(It.IsAny<CreatePassportCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(passport.Id);
        _mediatorMock.Setup(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user.ChatId);

        // Act
        await _passportService.AddUserPassport(user, passport);

        // Assert
        user.PassportId.Should().Be(passport.Id);
        _mediatorMock.Verify(x => x.Send(It.IsAny<CreatePassportCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        _mediatorMock.Verify(x => x.Send(It.IsAny<DeletePassportCommand>(), It.IsAny<CancellationToken>()), Times.Never);
        _mediatorMock.Verify(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AddUserPassport_WithExistingPassport_DeletesOldAndCreatesNew()
    {
        // Arrange
        var oldPassportId = Guid.NewGuid();
        var user = new User
        {
            Id = Guid.NewGuid(),
            ChatId = 123456789L,
            PassportId = oldPassportId
        };

        var newPassport = new Passport
        {
            Id = Guid.NewGuid(),
            GivenNames = "Jane",
            Surname = "Smith",
            DateOfBirth = new DateTime(1995, 5, 15).ToString(),
            IdNumber = "987654321"
        };

        _mediatorMock.Setup(x => x.Send(It.IsAny<DeletePassportCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(Unit.Value);
        _mediatorMock.Setup(x => x.Send(It.IsAny<CreatePassportCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(newPassport.Id);
        _mediatorMock.Setup(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user.ChatId);

        // Act
        await _passportService.AddUserPassport(user, newPassport);

        // Assert
        user.PassportId.Should().Be(newPassport.Id);
        _mediatorMock.Verify(x => x.Send(It.Is<DeletePassportCommand>(cmd => cmd.PassportId == oldPassportId), It.IsAny<CancellationToken>()), Times.Once);
        _mediatorMock.Verify(x => x.Send(It.IsAny<CreatePassportCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        _mediatorMock.Verify(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }
} 