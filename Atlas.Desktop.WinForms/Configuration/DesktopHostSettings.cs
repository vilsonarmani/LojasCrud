using System;
using System.Configuration;

namespace Atlas.Desktop.WinForms.Configuration
{
    internal class DesktopHostSettings
    {
        private DesktopHostSettings(string connectionStringName, string connectionString)
        {
            ConnectionStringName = connectionStringName;
            ConnectionString = connectionString;
        }

        public string ConnectionStringName { get; private set; }

        public string ConnectionString { get; private set; }

        public static DesktopHostSettings Load()
        {
            var connectionStringName = ConfigurationManager.AppSettings["Atlas.ConnectionStringName"];
            if (string.IsNullOrWhiteSpace(connectionStringName))
            {
                connectionStringName = "AtlasDb";
            }

            var settings = ConfigurationManager.ConnectionStrings[connectionStringName];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    string.Format("A connection string '{0}' nao foi encontrada no App.config.", connectionStringName));
            }

            return new DesktopHostSettings(connectionStringName, settings.ConnectionString);
        }
    }
}
