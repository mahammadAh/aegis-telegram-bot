using Domain.IRepositories;
using MediatR;

namespace Application.CQRS.Commands.UpdatePassport;

public class UpdatePassportCommandHandler : IRequestHandler<UpdatePassportCommand, Guid>
{
    private readonly IPassportRepository _passportRepository;

    public UpdatePassportCommandHandler(IPassportRepository passportRepository)
    {
        _passportRepository = passportRepository;
    }

    public async Task<Guid> Handle(UpdatePassportCommand request, CancellationToken cancellationToken)
    {
        return await _passportRepository.UpdateAsync(request.passport);
    }
} 