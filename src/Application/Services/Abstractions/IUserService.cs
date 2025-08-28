using Domain.Models.Entities;

namespace Application.Services.Abstractions;

public interface IUserService
{

    Task<User> GetOrCreateUserAsync(long chatId);


    public Task<User> UpdateUserStateCommand(User user, string newState);
}