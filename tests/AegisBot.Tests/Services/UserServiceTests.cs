using Application.CQRS.Commands.CreateUser;
using Application.CQRS.Commands.Queries.GetUserByChatId;
using Application.CQRS.Commands.UpdateUser;
using Application.Services.Concrete;
using Domain.Models.Entities;
using FluentAssertions;
using Moq;
using Xunit;

namespace AegisBot.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<MediatR.IMediator> _mediatorMock;
    private readonly UserService _userService;

    public UserServiceTests()
    {
        _mediatorMock = new Mock<MediatR.IMediator>();
        _userService = new UserService(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetOrCreateUserAsync_WithNewUser_CreatesAndReturnsUser()
    {
        // Arrange
        var chatId = 123456789L;
        var newUser = new User
        {
            Id = Guid.NewGuid(),
            ChatId = chatId,
            State = "None"
        };

        _mediatorMock.Setup(x => x.Send(It.IsAny<GetUserByChatIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User)null);
        _mediatorMock.Setup(x => x.Send(It.IsAny<CreateUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(chatId);

        // Act
        var result = await _userService.GetOrCreateUserAsync(chatId);

        // Assert
        result.Should().NotBeNull();
        result.ChatId.Should().Be(chatId);
        result.State.Should().Be("None");
        _mediatorMock.Verify(x => x.Send(It.IsAny<GetUserByChatIdQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        _mediatorMock.Verify(x => x.Send(It.IsAny<CreateUserCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetOrCreateUserAsync_WithExistingUser_ReturnsExistingUser()
    {
        // Arrange
        var chatId = 123456789L;
        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            ChatId = chatId,
            State = "AwaitingPassport"
        };

        _mediatorMock.Setup(x => x.Send(It.IsAny<GetUserByChatIdQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);

        // Act
        var result = await _userService.GetOrCreateUserAsync(chatId);

        // Assert
        result.Should().BeEquivalentTo(existingUser);
        _mediatorMock.Verify(x => x.Send(It.IsAny<GetUserByChatIdQuery>(), It.IsAny<CancellationToken>()), Times.Once);
        _mediatorMock.Verify(x => x.Send(It.IsAny<CreateUserCommand>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateUserStateCommand_WithValidUser_UpdatesStateAndReturnsUser()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            ChatId = 123456789L,
            State = "None"
        };
        var newState = "AwaitingPassport";

        _mediatorMock.Setup(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user.ChatId);

        // Act
        var result = await _userService.UpdateUserStateCommand(user, newState);

        // Assert
        result.Should().NotBeNull();
        result.State.Should().Be(newState);
        _mediatorMock.Verify(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateUserStateCommand_WithEmptyState_UpdatesToNone()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            ChatId = 123456789L,
            State = "AwaitingPassport"
        };
        var newState = "";

        _mediatorMock.Setup(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user.ChatId);

        // Act
        var result = await _userService.UpdateUserStateCommand(user, newState);

        // Assert
        result.Should().NotBeNull();
        result.State.Should().Be("None");
        _mediatorMock.Verify(x => x.Send(It.IsAny<UpdateUserCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }
} 