using Domain.Models.Entities;

namespace Domain.IRepositories;

public interface IUserRepository
{
    Task<long> CreateAsync(User user);
    
    Task<User> GetUserByChatIdAsync(long chatId);
    
    Task<long> UpdateAsync(User user);
    
    Task<int> GetTotalUsersCountAsync();
}