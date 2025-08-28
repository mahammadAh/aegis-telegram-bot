using Application.CQRS.Commands.CreateVRC;
using Application.CQRS.Commands.DeleteVRC;
using Application.CQRS.Commands.UpdateUser;
using Application.Services.Abstractions;
using Domain.Models.Entities;
using MediatR;

namespace Application.Services.Concrete;

public class VRCService : IVRCService
{
    
    private readonly IMediator _mediator;
    
    public VRCService(IMediator mediator)
    {
        _mediator = mediator;
    }

    
    public async Task AddUserVRC(User user, VRC vrc)
    {
        if (user.VRCId == Guid.Empty)
        {
            await _mediator.Send(new CreateVRCCommand(vrc));
            
        }
        else if (user.VRCId != Guid.Empty)
        {
            await _mediator.Send(new DeleteVRCCommand(user.VRCId));
            await _mediator.Send(new CreateVRCCommand(vrc));
        }
        
        user.VRCId = vrc.Id;

        await _mediator.Send(new UpdateUserCommand(user));
        
    }
}