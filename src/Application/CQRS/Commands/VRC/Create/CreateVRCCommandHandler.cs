using Domain.IRepositories;
using MediatR;

namespace Application.CQRS.Commands.CreateVRC;


public class CreateVRCCommandHandler : IRequestHandler<CreateVRCCommand, Guid>
{
    private readonly IVRCRepository _vrcRepository;

    public CreateVRCCommandHandler(IVRCRepository vrcRepository)
    {
        _vrcRepository = vrcRepository;
    }

    public async Task<Guid> Handle(CreateVRCCommand request, CancellationToken cancellationToken)
    {
        return await _vrcRepository.CreateAsync(request.vrc);
    }
}