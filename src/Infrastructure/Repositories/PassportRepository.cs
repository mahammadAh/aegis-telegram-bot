using Dapper;
using Domain.IRepositories;
using Domain.Models.Entities;
using Infrastructure.Databases.Abstract;

namespace Infrastructure.Repositories;

public class PassportRepository : IPassportRepository
{
    private readonly IDatabase _dbConnection;
    
    public PassportRepository(IDatabase dbConenction) => _dbConnection = dbConenction;
    
    public async Task<Guid> CreateAsync(Passport passport)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = @"INSERT INTO Passports
                    (Id, GivenNames, Surname, DateOfBirth, PlaceOfBirth, Gender, IdNumber, CountryCode, DateOfIssue, ExpiryDate, CreatedDate)
                    VALUES
                    (@Id, @GivenNames, @Surname, @DateOfBirth, @PlaceOfBirth, @Gender, @IdNumber, @CountryCode, @DateOfIssue, @ExpiryDate, @CreatedDate)";
            await db.ExecuteAsync(sql, passport);
        }
        
        return passport.Id;
    }

    public async Task<Passport> GetByIdAsync(Guid id)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = "SELECT * FROM Passports WHERE Id = @Id";
            return await db.QueryFirstOrDefaultAsync<Passport>(sql, new { Id = id });
        }
    }

    public async Task<Guid> UpdateAsync(Passport passport)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = @"UPDATE Passports SET
                    GivenNames = @GivenNames,
                    Surname = @Surname,
                    DateOfBirth = @DateOfBirth,
                    PlaceOfBirth = @PlaceOfBirth,
                    Gender = @Gender,
                    IdNumber = @IdNumber,
                    CountryCode = @CountryCode,
                    DateOfIssue = @DateOfIssue,
                    ExpiryDate = @ExpiryDate,
                    ModifiedDate = @ModifiedDate
                  WHERE Id = @Id";
            await db.ExecuteAsync(sql, passport);
        }
        
        return passport.Id;
    }

    public async Task DeleteAsync(Guid id)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            const string sql = "DELETE FROM Passports WHERE Id = @Id";
            await db.ExecuteAsync(sql, new { Id = id });
        }
    }
}