using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Commands.CreatePassport;

public record CreatePassportCommand(Passport passport) : IRequest<Guid>;