using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;
using Lojas.Application.Services;
using Lojas.Infrastructure.SqlServer.Data;
using Lojas.Infrastructure.SqlServer.Initialization;
using Lojas.Infrastructure.SqlServer.Repositories;

namespace Lojas.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            try
            {
                var connectionString = ConfigurationManager.ConnectionStrings["LojasCrudDb"].ConnectionString;
                var connectionFactory = new SqlConnectionFactory(connectionString);
                var initializer = new SqlServerDatabaseInitializer(connectionFactory);
                var repository = new SqlServerLojaRepository(connectionFactory);
                var appService = new LojaAppService(repository, initializer);

                appService.Inicializar();

                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
                System.Windows.Forms.Application.Run(new Forms.MainForm(appService));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    BuildStartupMessage(ex),
                    "Lojas CRUD",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static string BuildStartupMessage(Exception ex)
        {
            var sqlException = ex as SqlException;
            if (sqlException != null)
            {
                if (sqlException.Message.IndexOf("Local DB", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return "Não foi possível iniciar a aplicação porque o SQL Server LocalDB não está disponível nesta máquina." +
                           Environment.NewLine + Environment.NewLine +
                           "Instale o LocalDB ou altere a connection string do App.config para uma instância SQL Server disponível." +
                           Environment.NewLine + Environment.NewLine +
                           sqlException.Message;
                }

                if (sqlException.Message.IndexOf("CREATE DATABASE permission denied", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    sqlException.Message.IndexOf("CREATE TABLE permission denied", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return "Não foi possível iniciar a aplicação porque o utilizador atual não tem permissões para criar a base ou a tabela." +
                           Environment.NewLine + Environment.NewLine +
                           "Use uma instância com permissões adequadas ou pré-crie a base e o esquema." +
                           Environment.NewLine + Environment.NewLine +
                           sqlException.Message;
                }
            }

            return "Não foi possível iniciar a aplicação." + Environment.NewLine + Environment.NewLine + ex.Message;
        }
    }
}
