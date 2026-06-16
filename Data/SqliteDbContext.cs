using Microsoft.Data.Sqlite;
using System.Data;

namespace TenderManagementAPI.Data
{
    public class SqliteDbContext : IDisposable
    {
        private static SqliteConnection? _sharedConnection;
        private readonly string _connectionString;

        public SqliteDbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? "Data Source=file::memory:?cache=shared";
        }

        public IDbConnection CreateConnection()
        {
            if (_sharedConnection == null)
            {
                _sharedConnection = new SqliteConnection(_connectionString);
                _sharedConnection.Open();
            }
            return _sharedConnection;
        }

        public void Dispose()
        {
            _sharedConnection?.Dispose();
        }
    }
}