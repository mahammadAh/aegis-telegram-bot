using Dapper;
using Domain.IRepositories;
using Domain.Models.Entities;
using Infrastructure.Databases.Abstract;

namespace Infrastructure.Repositories;

public class PolicyRepository : IPolicyRepository
{
    private readonly IDatabase _dbConnection;
    
    public PolicyRepository(IDatabase dbConnection) => _dbConnection = dbConnection;
    
    public async Task<Guid> CreateAsync(Policy policy)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = @"INSERT INTO Policies
                    (Id, UserId, PolicyNumber, Status, FilePath, IssueDate, ExpiryDate, Price, CreatedDate)
                    VALUES
                    (@Id, @UserId, @PolicyNumber, @Status, @FilePath, @IssueDate, @ExpiryDate, @Price, @CreatedDate)";
            await db.ExecuteAsync(sql, policy);
        }
        return policy.Id;
    }

    public async Task<Policy> GetByIdAsync(Guid id)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            return await db.QueryFirstOrDefaultAsync<Policy>("SELECT * FROM Policies WHERE Id = @Id", new { Id = id });
        }
    }



    public async Task<List<Policy>> GetByStatusAsync(string status)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var result = await db.QueryAsync<Policy>("SELECT * FROM Policies WHERE Status = @Status ORDER BY CreatedDate DESC", new { Status = status });
            return result.ToList();
        }
    }



    public async Task<int> GetTotalPoliciesIssuedAsync()
    {
        using (var db = _dbConnection.CreateConnection())
        {
            return await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Policies WHERE Status = 'Issued'");
        }
    }

    public async Task<int> GetTotalPoliciesFailedAsync()
    {
        using (var db = _dbConnection.CreateConnection())
        {
            return await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Policies WHERE Status = 'Failed'");
        }
    }

    public async Task<int> GetTotalPoliciesPendingAsync()
    {
        using (var db = _dbConnection.CreateConnection())
        {
            return await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Policies WHERE Status = 'Pending'");
        }
    }

    public async Task<decimal> GetTotalRevenueAsync()
    {
        using (var db = _dbConnection.CreateConnection())
        {
            return await db.ExecuteScalarAsync<decimal>("SELECT ISNULL(SUM(Price), 0) FROM Policies WHERE Status = 'Issued'");
        }
    }

    public async Task<int> GetTotalPoliciesCountAsync()
    {
        using (var db = _dbConnection.CreateConnection())
        {
            return await db.ExecuteScalarAsync<int>("SELECT COUNT(*) FROM Policies");
        }
    }
} 