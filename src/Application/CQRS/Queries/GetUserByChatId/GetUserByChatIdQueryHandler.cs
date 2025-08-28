using Domain.IRepositories;
using Domain.Models.Entities;
using MediatR;

namespace Application.CQRS.Commands.Queries.GetUserByChatId;

public class GetUserByChatIdQueryHandler : IRequestHandler<GetUserByChatIdQuery, User>
{
    private readonly IUserRepository _userRepository;

    public GetUserByChatIdQueryHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<User> Handle(GetUserByChatIdQuery request, CancellationToken cancellationToken)
    {
        return await _userRepository.GetUserByChatIdAsync(request.ChatId);
    }
}
