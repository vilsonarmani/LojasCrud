using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using Atlas.Desktop.WinForms.Bootstrap;
using Atlas.Desktop.WinForms.Configuration;

namespace Atlas.Desktop.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            try
            {
                var settings = DesktopHostSettings.Load();
                var bootstrapper = new DesktopStoresBootstrapper(settings);
                var mainForm = bootstrapper.BuildMainForm();

                System.Windows.Forms.Application.EnableVisualStyles();
                System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
                System.Windows.Forms.Application.Run(mainForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    BuildStartupMessage(ex),
                    "ATLAS",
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
                    return "Nao foi possivel iniciar a aplicacao porque o SQL Server LocalDB nao esta disponivel nesta maquina." +
                           Environment.NewLine + Environment.NewLine +
                           "Instale o LocalDB ou altere a connection string do App.config para uma instancia SQL Server disponivel." +
                           Environment.NewLine + Environment.NewLine +
                           sqlException.Message;
                }

                if (sqlException.Message.IndexOf("CREATE DATABASE permission denied", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    sqlException.Message.IndexOf("CREATE TABLE permission denied", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return "Nao foi possivel iniciar a aplicacao porque o utilizador atual nao tem permissoes para criar a base ou a tabela." +
                           Environment.NewLine + Environment.NewLine +
                           "Use uma instancia com permissoes adequadas ou pre-crie a base e o esquema." +
                           Environment.NewLine + Environment.NewLine +
                           sqlException.Message;
                }
            }

            return "Nao foi possivel iniciar a aplicacao." + Environment.NewLine + Environment.NewLine + ex.Message;
        }
    }
}
