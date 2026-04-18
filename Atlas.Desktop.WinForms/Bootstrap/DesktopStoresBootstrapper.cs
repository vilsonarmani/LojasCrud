using Atlas.Application.Stores.Services;
using Atlas.Contracts.Stores.Services;
using Atlas.Desktop.WinForms.Configuration;
using Atlas.Desktop.WinForms.Features.Stores.Forms;
using Atlas.Infrastructure.SqlServer.Data;
using Atlas.Infrastructure.SqlServer.Initialization;
using Atlas.Infrastructure.SqlServer.Stores.Repositories;

namespace Atlas.Desktop.WinForms.Bootstrap
{
    internal class DesktopStoresBootstrapper
    {
        private readonly DesktopHostSettings _settings;

        public DesktopStoresBootstrapper(DesktopHostSettings settings)
        {
            _settings = settings;
        }

        public MainForm BuildMainForm()
        {
            var appService = BuildStoresAppService();
            appService.Inicializar();
            return new MainForm(appService);
        }

        private ILojaAppService BuildStoresAppService()
        {
            var connectionFactory = new SqlConnectionFactory(_settings.ConnectionString);
            var initializer = new SqlServerDatabaseInitializer(connectionFactory);
            var repository = new SqlServerLojaRepository(connectionFactory);
            return new LojaAppService(repository, initializer);
        }
    }
}
