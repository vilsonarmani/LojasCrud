using System;
using Atlas.Application.Stores.Services;
using Atlas.Contracts.Stores.Services;
using Atlas.Infrastructure.SqlServer.Data;
using Atlas.Infrastructure.SqlServer.Initialization;
using Atlas.Infrastructure.SqlServer.Stores.Repositories;
using Atlas.WebForms.Configuration;

namespace Atlas.WebForms.Bootstrap
{
    internal static class WebStoresBootstrapper
    {
        private static readonly object SyncRoot = new object();
        private static bool _initialized;
        private static string _initializationErrorMessage;

        public static string InitializationErrorMessage
        {
            get { return _initializationErrorMessage; }
        }

        public static void InitializeApplication()
        {
            if (_initialized)
            {
                return;
            }

            lock (SyncRoot)
            {
                if (_initialized)
                {
                    return;
                }

                try
                {
                    CreateStoreAppService().Inicializar();
                    _initializationErrorMessage = null;
                }
                catch (Exception ex)
                {
                    _initializationErrorMessage = ex.Message;
                }
                finally
                {
                    _initialized = true;
                }
            }
        }

        public static ILojaAppService CreateStoreAppService()
        {
            var settings = WebHostSettings.Load();
            var connectionFactory = new SqlConnectionFactory(settings.ConnectionString);
            var initializer = new SqlServerDatabaseInitializer(connectionFactory);
            var repository = new SqlServerLojaRepository(connectionFactory);
            return new LojaAppService(repository, initializer);
        }
    }
}
