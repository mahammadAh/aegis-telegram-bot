using Application.CQRS.Commands.Queries.GetUserByChatId;
using Domain.IRepositories;
using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Queries.GetPassportByGuid;


public class GetPassportByGuidQueryHandler : IRequestHandler<GetPassportByGuidQuery, Passport>
{
    private readonly IPassportRepository _passportRepository;

    public GetPassportByGuidQueryHandler(IPassportRepository passportRepository)
    {
        _passportRepository = passportRepository;
    }

    public async Task<Passport> Handle(GetPassportByGuidQuery request, CancellationToken cancellationToken)
    {
        return await _passportRepository.GetByIdAsync(request.id);
    }
}