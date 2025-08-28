using Dapper;
using Domain.IRepositories;
using Domain.Models.Entities;
using Infrastructure.Databases.Abstract;

namespace Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly IDatabase _dbConnection;
    
    public DocumentRepository(IDatabase dbConnection) => _dbConnection = dbConnection;
    
    public async Task<Guid> CreateAsync(Document document)
    {
        using (var db = _dbConnection.CreateConnection())
        {
            var sql = @"INSERT INTO Documents
                    (Id, UserId, DocumentType, FilePath, FileName, FileSize, UploadDate, CreatedDate)
                    VALUES
                    (@Id, @UserId, @DocumentType, @FilePath, @FileName, @FileSize, @UploadDate, @CreatedDate)";
            await db.ExecuteAsync(sql, document);
        }
        return document.Id;
    }


} 