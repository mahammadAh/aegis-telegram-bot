using Dapper;
using Domain.IRepositories;
using Domain.Models.Entities;
using Infrastructure.Databases.Abstract;

namespace Infrastructure.Repositories;

public class AdminUserRepository : IAdminUserRepository
{
    private readonly IDatabase _dbConnection;
    
    public AdminUserRepository(IDatabase dbConnection) => _dbConnection = dbConnection;
    
    public async Task<Guid> CreateAsync(AdminUser adminUser)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = @"INSERT INTO AdminUsers
                    (Id, ChatId, Username, IsActive, CreatedDate)
                    VALUES
                    (@Id, @ChatId, @Username, @IsActive, @CreatedDate)";
            await db.ExecuteAsync(sql, adminUser);
        }
        return adminUser.Id;
    }



    public async Task<bool> IsAdminAsync(long chatId)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var count = await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM AdminUsers WHERE ChatId = @ChatId AND IsActive = 1", new { ChatId = chatId });
            return count > 0;
        }
    }
} 