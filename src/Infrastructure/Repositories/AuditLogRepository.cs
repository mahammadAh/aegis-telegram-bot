using Dapper;
using Domain.IRepositories;
using Domain.Models.Entities;
using Infrastructure.Databases.Abstract;

namespace Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly IDatabase _dbConnection;
    
    public AuditLogRepository(IDatabase dbConnection) => _dbConnection = dbConnection;
    
    public async Task<Guid> CreateAsync(AuditLog auditLog)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = @"INSERT INTO AuditLogs
                    (Id, UserId, Action, Details, OldState, NewState, CreatedDate)
                    VALUES
                    (@Id, @UserId, @Action, @Details, @OldState, @NewState, @CreatedDate)";
            await db.ExecuteAsync(sql, auditLog);
        }
        return auditLog.Id;
    }


} 