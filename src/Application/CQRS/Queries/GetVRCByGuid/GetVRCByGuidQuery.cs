using MediatR;

namespace Application.CQRS.Queries.GetVRCByGuid;

public record GetVRCByGuidQuery(Guid VRCId) : IRequest<Domain.Models.Entities.VRC>;