using MediatR;

namespace Application.CQRS.Commands.DeleteVRC;

public record DeleteVRCCommand(Guid VrcId) : IRequest<Unit>;