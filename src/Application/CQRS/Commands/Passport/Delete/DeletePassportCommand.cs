using MediatR;

namespace Application.CQRS.Commands.DeletePassport;

public record DeletePassportCommand(Guid PassportId) : IRequest<Unit>;