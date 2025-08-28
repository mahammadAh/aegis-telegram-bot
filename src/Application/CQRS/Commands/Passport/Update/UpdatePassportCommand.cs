using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Commands.UpdatePassport;

public record UpdatePassportCommand(Passport passport) : IRequest<Guid>; 