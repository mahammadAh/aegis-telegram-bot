using Domain.IRepositories;
using MediatR;

namespace Application.CQRS.Commands.UpdateVRC;

public class UpdateVRCCommandHandler : IRequestHandler<UpdateVRCCommand, Guid>
{
    private readonly IVRCRepository _vrcRepository;

    public UpdateVRCCommandHandler(IVRCRepository vrcRepository)
    {
        _vrcRepository = vrcRepository;
    }

    public async Task<Guid> Handle(UpdateVRCCommand request, CancellationToken cancellationToken)
    {
        return await _vrcRepository.UpdateAsync(request.vrc);
    }
} 