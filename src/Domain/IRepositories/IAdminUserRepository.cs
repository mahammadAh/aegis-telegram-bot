using Domain.Models.Entities;

namespace Domain.IRepositories;

public interface IAdminUserRepository
{
    Task<Guid> CreateAsync(AdminUser adminUser);
    Task<bool> IsAdminAsync(long chatId);
} 