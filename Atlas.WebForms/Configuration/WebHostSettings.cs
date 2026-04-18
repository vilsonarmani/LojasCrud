using System;
using System.Configuration;
using System.Web.Configuration;

namespace Atlas.WebForms.Configuration
{
    internal class WebHostSettings
    {
        private WebHostSettings(string connectionStringName, string connectionString)
        {
            ConnectionStringName = connectionStringName;
            ConnectionString = connectionString;
        }

        public string ConnectionStringName { get; private set; }

        public string ConnectionString { get; private set; }

        public static WebHostSettings Load()
        {
            var connectionStringName = WebConfigurationManager.AppSettings["Atlas.ConnectionStringName"];
            if (string.IsNullOrWhiteSpace(connectionStringName))
            {
                connectionStringName = "AtlasDb";
            }

            var settings = WebConfigurationManager.ConnectionStrings[connectionStringName];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    string.Format("A connection string '{0}' nao foi encontrada no Web.config.", connectionStringName));
            }

            return new WebHostSettings(connectionStringName, settings.ConnectionString);
        }
    }
}
