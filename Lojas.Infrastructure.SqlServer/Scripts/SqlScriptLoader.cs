using System.IO;
using System.Reflection;

namespace Lojas.Infrastructure.SqlServer.Scripts
{
    internal static class SqlScriptLoader
    {
        public static string Load(string fileName)
        {
            var resourceName = "Lojas.Infrastructure.SqlServer.Scripts." + fileName;
            var assembly = Assembly.GetExecutingAssembly();

            using (var stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                {
                    throw new FileNotFoundException("Não foi possível localizar o script SQL: " + fileName);
                }

                using (var reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}
