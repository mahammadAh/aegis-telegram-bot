using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Commands.CreateUser;


public record CreateUserCommand(User user) : IRequest<long>;
