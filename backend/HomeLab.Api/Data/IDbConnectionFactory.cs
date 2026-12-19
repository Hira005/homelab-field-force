using System.Data;
using MySqlConnector;

namespace HomeLab.Api.Data;

/// <summary>Gives repositories a database connection without knowing how it is made.</summary>
public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}

public class MySqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public MySqlConnectionFactory(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection CreateConnection() => new MySqlConnection(_connectionString);
}
