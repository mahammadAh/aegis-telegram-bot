using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Commands.CreatePolicy;

public record CreatePolicyCommand(Policy Policy) : IRequest<Guid>; 