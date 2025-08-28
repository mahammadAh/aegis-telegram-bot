using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Commands.CreateVRC;

public record CreateVRCCommand(VRC vrc) : IRequest<Guid>;