using Dapper;
using Domain.IRepositories;
using Domain.Models.Entities;
using Infrastructure.Databases.Abstract;

namespace Infrastructure.Repositories;

public class ConversationRepository : IConversationRepository
{
    private readonly IDatabase _dbConnection;
    
    public ConversationRepository(IDatabase dbConnection) => _dbConnection = dbConnection;
    
    public async Task<Guid> CreateAsync(Conversation conversation)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = @"INSERT INTO Conversations
                    (Id, UserId, Request, Response, Model, TokensUsed, CreatedDate)
                    VALUES
                    (@Id, @UserId, @Request, @Response, @Model, @TokensUsed, @CreatedDate)";
            await db.ExecuteAsync(sql, conversation);
        }
        return conversation.Id;
    }


} 