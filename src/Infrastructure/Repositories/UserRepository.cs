using Dapper;
using Domain.IRepositories;
using Domain.Models.Entities;
using Infrastructure.Databases;
using Infrastructure.Databases.Abstract;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDatabase _dbConnection;
    
    public UserRepository(IDatabase dbConenction) => _dbConnection = dbConenction;
    
    public async Task<long> CreateAsync(User user)
    {

        using (var db = _dbConnection.CreateConnection())
        {
            var sql = @"INSERT INTO Users (Id,CreatedDate ,ChatId, State, PassportFilePath , VrcFilePath , PassportId, VRCId,PdfPath) VALUES (@Id, @CreatedDate ,@ChatId, @State , @PassportFilePath, @VrcFilePath, @PassportId, @VRCId,@PdfPath)";
            await db.ExecuteAsync(sql, user);
            
            return user.ChatId;
        }
    }

    public async Task<User> GetUserByChatIdAsync(long chatId)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = "SELECT * FROM Users WHERE ChatId = @ChatId";

            return await db.QueryFirstOrDefaultAsync<User>(sql, new { ChatId = chatId });
        }
        
    }

    public async Task<long> UpdateAsync(User user)
    {
        using (var db = _dbConnection.CreateConnection())
        {

            var sql = @"UPDATE Users 
                SET State = @State, 
                    ModifiedDate = @ModifiedDate, 
                    PassportFilePath = @PassportFilePath,
                    VrcFilePath = @VrcFilePath, 
                    PassportId = @PassportId, 
                    VRCId = @VRCId,
                    PdfPath = @PdfPath
                WHERE ChatId = @ChatId";

            await db.ExecuteAsync(sql, new
            {
                State = user.State,
                ModifiedDate = DateTime.UtcNow,
                PassportFilePath = user.PassportFilePath,
                VrcFilePath = user.VrcFilePath,
                PassportId = user.PassportId,
                VRCId = user.VRCId,
                PdfPath = user.PdfPath,
                ChatId = user.ChatId
            });
        }

        return user.ChatId;
    }

    public async Task<int> GetTotalUsersCountAsync()
    {
        using (var db = _dbConnection.CreateConnection())
        {
            return await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Users");
        }
    }
}