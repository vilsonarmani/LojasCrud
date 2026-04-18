using System.Data.SqlClient;
using Atlas.Infrastructure.SqlServer.Configuration;

namespace Atlas.Infrastructure.SqlServer.Data
{
    public class SqlConnectionFactory
    {
        private readonly SqlServerSettings _settings;

        public SqlConnectionFactory(string connectionString)
        {
            _settings = new SqlServerSettings(connectionString);
        }

        public SqlServerSettings Settings
        {
            get { return _settings; }
        }

        public SqlConnection CreateDatabaseConnection()
        {
            return new SqlConnection(_settings.ConnectionString);
        }

        public SqlConnection CreateMasterConnection()
        {
            var builder = new SqlConnectionStringBuilder(_settings.ConnectionString);
            builder.InitialCatalog = "master";
            return new SqlConnection(builder.ConnectionString);
        }
    }
}

