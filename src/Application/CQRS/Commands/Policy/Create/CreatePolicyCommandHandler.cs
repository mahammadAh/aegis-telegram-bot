using Domain.IRepositories;
using MediatR;

namespace Application.CQRS.Commands.CreatePolicy;

public class CreatePolicyCommandHandler : IRequestHandler<CreatePolicyCommand, Guid>
{
    private readonly IPolicyRepository _policyRepository;

    public CreatePolicyCommandHandler(IPolicyRepository policyRepository)
    {
        _policyRepository = policyRepository;
    }

    public async Task<Guid> Handle(CreatePolicyCommand request, CancellationToken cancellationToken)
    {
        return await _policyRepository.CreateAsync(request.Policy);
    }
} 