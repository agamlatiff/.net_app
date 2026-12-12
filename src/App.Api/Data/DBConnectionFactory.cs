using Npgsql;

namespace App.Api.Data;

public class DBConnectionFactory(IConfiguration configuration)
{
    private readonly string _connectionString = configuration.GetConnectionString("Postgres") ?? throw new InvalidOperationException("Connection string 'Postgres' is not found.");

    public NpgsqlConnection CreateConnection() => new(_connectionString);
}