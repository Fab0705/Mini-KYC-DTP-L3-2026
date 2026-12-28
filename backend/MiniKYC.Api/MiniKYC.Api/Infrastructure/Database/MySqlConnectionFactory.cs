using MySqlConnector;

namespace MiniKYC.Api.Infrastructure.Database;

public sealed class MySqlConnectionFactory(string connectionString)
{
    public async Task<MySqlConnection> OpenAsync(CancellationToken cancellationToken)
    {
        var connection = new MySqlConnection(connectionString);
        try
        {
            await connection.OpenAsync(cancellationToken);
            return connection;
        }
        catch
        {
            await connection.DisposeAsync();
            throw;
        }
    }
}
