using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Commands.Queries.GetUserByChatId;

public record GetUserByChatIdQuery(long ChatId) : IRequest<User>;