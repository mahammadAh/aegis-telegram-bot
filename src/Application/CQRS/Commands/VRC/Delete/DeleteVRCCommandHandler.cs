using Domain.IRepositories;
using MediatR;

namespace Application.CQRS.Commands.DeleteVRC;

public class DeleteVRCCommandHandler : IRequestHandler<DeleteVRCCommand, Unit>
{
    private readonly IVRCRepository _vrcRepository;

    public DeleteVRCCommandHandler(IVRCRepository vrcRepository)
    {
        _vrcRepository = vrcRepository;
    }

    public async Task<Unit> Handle(DeleteVRCCommand request, CancellationToken cancellationToken)
    {
        await _vrcRepository.DeleteAsync(request.VrcId);
        return Unit.Value;
    }
}