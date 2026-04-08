using Microsoft.Extensions.Configuration;

namespace FuncionDatosWinForms.Configuration
{
    public static class AppConfig
    {
        private static IConfigurationRoot? _configuration;

        public static void Init(string basePath)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            _configuration = builder.Build();
        }

        public static string ObtenerBaseUrlApi()
        {
            if (_configuration == null)
                throw new InvalidOperationException("Configuración no inicializada. Llame a AppConfig.Init().");

            return _configuration.GetSection("Api")?.GetValue<string>("BaseUrl") ?? string.Empty;
        }
    }
}
