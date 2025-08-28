using Domain.IRepositories;
using MediatR;

namespace Application.CQRS.Commands.CreatePassport;


public class CreatePassportCommandHandler : IRequestHandler<CreatePassportCommand, Guid>
{
    private readonly IPassportRepository _passportRepository;

    public CreatePassportCommandHandler(IPassportRepository passportRepository)
    {
        _passportRepository = passportRepository;
    }

    public async Task<Guid> Handle(CreatePassportCommand request, CancellationToken cancellationToken)
    {
        return await _passportRepository.CreateAsync(request.passport);
    }
}