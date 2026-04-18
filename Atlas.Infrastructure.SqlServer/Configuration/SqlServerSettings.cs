using System.Data.SqlClient;

namespace Atlas.Infrastructure.SqlServer.Configuration
{
    public class SqlServerSettings
    {
        public SqlServerSettings(string connectionString)
        {
            var builder = new SqlConnectionStringBuilder(connectionString);

            ConnectionString = builder.ConnectionString;
            DatabaseName = builder.InitialCatalog;
            ServerName = builder.DataSource;
        }

        public string ConnectionString { get; private set; }
        public string DatabaseName { get; private set; }
        public string ServerName { get; private set; }
    }
}

