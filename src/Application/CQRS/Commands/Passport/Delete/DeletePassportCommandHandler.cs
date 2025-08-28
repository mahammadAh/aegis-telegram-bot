using Domain.IRepositories;
using MediatR;

namespace Application.CQRS.Commands.DeletePassport;

public class DeletePassportCommandHandler : IRequestHandler<DeletePassportCommand, Unit>
{
    private readonly IPassportRepository _passportRepository;

    public DeletePassportCommandHandler(IPassportRepository passportRepository)
    {
        _passportRepository = passportRepository;
    }

    public async Task<Unit> Handle(DeletePassportCommand request, CancellationToken cancellationToken)
    {
        await _passportRepository.DeleteAsync(request.PassportId);
        return Unit.Value;
    }
}