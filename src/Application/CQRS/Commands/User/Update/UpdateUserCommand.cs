using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Commands.UpdateUser;


public record UpdateUserCommand(User user) : IRequest<long>;