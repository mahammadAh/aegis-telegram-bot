using Dapper;
using Domain.IRepositories;
using Domain.Models.Entities;
using Infrastructure.Databases.Abstract;

namespace Infrastructure.Repositories;

public class VRCRepository : IVRCRepository
{
    private readonly IDatabase _dbConnection;
    
    public VRCRepository(IDatabase dbConenction) => _dbConnection = dbConenction;
    
    public async Task<Guid> CreateAsync(VRC vrc)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = @"INSERT INTO VRCs
                    (Id, FullName, ManufactureDate, VIN, CreatedDate)
                    VALUES
                    (@Id, @FullName, @ManufactureDate, @VIN, @CreatedDate)";
            await db.ExecuteAsync(sql, vrc);
        }
        return vrc.Id;
    }

    public async Task<VRC> GetByIdAsync(Guid id)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            return await db.QueryFirstOrDefaultAsync<VRC>("SELECT * FROM VRCs WHERE Id = @Id", new { Id = id });
        }
    }

    public async Task<Guid> UpdateAsync(VRC vrc)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = @"UPDATE VRCs SET
                    FullName = @FullName,
                    ManufactureDate = @ManufactureDate,
                    VIN = @VIN,
                    ModifiedDate = @ModifiedDate
                  WHERE Id = @Id";
            await db.ExecuteAsync(sql, vrc);
        }
        return vrc.Id;
    }

    public async Task DeleteAsync(Guid id)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            const string sql = "DELETE FROM VRCs WHERE Id = @Id";
            await db.ExecuteAsync(sql, new { Id = id });
        }
    }
}