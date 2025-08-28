using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Commands.UpdateVRC;

public record UpdateVRCCommand(VRC vrc) : IRequest<Guid>; 