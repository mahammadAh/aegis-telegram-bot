using Application.CQRS.Commands.CreatePassport;
using Application.CQRS.Commands.DeletePassport;
using Application.CQRS.Commands.UpdateUser;
using Application.Services.Abstractions;
using Domain.Models.Entities;
using MediatR;

namespace Application.Services.Concrete;

public class PassportService : IPassportService
{
    private readonly IMediator _mediator;

    public PassportService(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    public async Task AddUserPassport(User user, Passport passport)
    {
        if (user.PassportId == Guid.Empty)
        {
            await _mediator.Send(new CreatePassportCommand(passport));
            
        }
        else if (user.PassportId != Guid.Empty)
        {
            await _mediator.Send(new DeletePassportCommand(user.PassportId));
            await _mediator.Send(new CreatePassportCommand(passport));
        }
        
        user.PassportId = passport.Id;

        await _mediator.Send(new UpdateUserCommand(user));
    }
}