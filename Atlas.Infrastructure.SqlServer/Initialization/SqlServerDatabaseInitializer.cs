using System.Data.SqlClient;
using Atlas.Contracts.Infrastructure;
using Atlas.Infrastructure.SqlServer.Data;
using Atlas.Infrastructure.SqlServer.Scripts;

namespace Atlas.Infrastructure.SqlServer.Initialization
{
    public class SqlServerDatabaseInitializer : IDatabaseInitializer
    {
        private readonly SqlConnectionFactory _connectionFactory;

        public SqlServerDatabaseInitializer(SqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public void Initialize()
        {
            EnsureDatabase();
            EnsureSchema();
        }

        private void EnsureDatabase()
        {
            using (var connection = _connectionFactory.CreateMasterConnection())
            {
                connection.Open();

                var rawScript = SqlScriptLoader.Load("CreateDatabase.sql");
                var script = rawScript
                    .Replace("{{DatabaseNameLiteral}}", EscapeSqlLiteral(_connectionFactory.Settings.DatabaseName))
                    .Replace("{{DatabaseNameIdentifier}}", EscapeIdentifier(_connectionFactory.Settings.DatabaseName));

                using (var command = new SqlCommand(script, connection))
                {
                    command.CommandTimeout = 60;
                    command.ExecuteNonQuery();
                }
            }
        }

        private void EnsureSchema()
        {
            using (var connection = _connectionFactory.CreateDatabaseConnection())
            {
                connection.Open();

                using (var command = new SqlCommand(SqlScriptLoader.Load("CreateSchema.sql"), connection))
                {
                    command.CommandTimeout = 60;
                    command.ExecuteNonQuery();
                }
            }
        }

        private static string EscapeSqlLiteral(string value)
        {
            return (value ?? string.Empty).Replace("'", "''");
        }

        private static string EscapeIdentifier(string value)
        {
            return "[" + (value ?? string.Empty).Replace("]", "]]") + "]";
        }
    }
}

