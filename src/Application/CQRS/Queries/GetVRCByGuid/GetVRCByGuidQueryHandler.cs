using Application.CQRS.Queries.GetVRCByGuid;
using Domain.IRepositories;
using MediatR;

namespace Application.CQRS.Queries.GetVRCByGuid;

public class GetVRCByGuidQueryHandler : IRequestHandler<GetVRCByGuidQuery, Domain.Models.Entities.VRC>
{
    private readonly IVRCRepository _vrcRepository;

    public GetVRCByGuidQueryHandler(IVRCRepository vrcRepository)
    {
        _vrcRepository = vrcRepository;
    }

    public async Task<Domain.Models.Entities.VRC> Handle(GetVRCByGuidQuery request, CancellationToken cancellationToken)
    {
        return await _vrcRepository.GetByIdAsync(request.VRCId);
    }
}