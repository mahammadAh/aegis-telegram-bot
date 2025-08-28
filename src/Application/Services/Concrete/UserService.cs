using Application.CQRS.Commands.CreateUser;
using Application.CQRS.Commands.Queries.GetUserByChatId;
using Application.CQRS.Commands.UpdateUser;
using Application.Services.Abstractions;
using Domain.Models.Entities;
using MediatR;

namespace Application.Services.Concrete;

public class UserService: IUserService
{
    private readonly IMediator _mediator;

    public UserService(IMediator mediator)
    {
        _mediator = mediator;
    }
    public async Task<User> GetOrCreateUserAsync(long chatId)
    {
        User user = null;
        
        user = await _mediator.Send(new GetUserByChatIdQuery(chatId));

        if (user == null)
        {
            user = new User{ ChatId = chatId };
            
            await _mediator.Send(new CreateUserCommand(user));
        }

        return user;

    }
    
    public async Task<User> UpdateUserStateCommand(User user , string newState)
    {
        user.State = string.IsNullOrEmpty(newState) ? "None" : newState;
        
        await _mediator.Send(new UpdateUserCommand(user));
        
        return user;
    }
}