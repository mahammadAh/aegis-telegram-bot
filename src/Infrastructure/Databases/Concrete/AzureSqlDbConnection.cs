using System.Data;
using System.Data.SqlClient;
using Infrastructure.Databases.Abstract;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Databases.Concrete;

public class AzureSqlDbConnection : IDatabase
{
    private Lazy<IDbConnection> _connection = new();
    private readonly string _connectionString;
    
    public AzureSqlDbConnection(IConfiguration configuration, string optionsSection = "AzureSql")
    {
        _connectionString = configuration.GetConnectionString(optionsSection)
                            ?? throw new ArgumentNullException(nameof(configuration), "Connection string cannot be null. Check your connection string");
    }
    
    public IDbConnection CreateConnection()
    {
        _connection = new Lazy<IDbConnection>(() => new SqlConnection (_connectionString));
        return _connection.Value;
    }
}