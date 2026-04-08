using System;
using System.Windows.Forms;
using System.IO;
using FuncionDatosWinForms.Configuration;

namespace FuncionDatosWinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Inicializar configuración desde el directorio de la aplicación
            var basePath = AppContext.BaseDirectory;
            AppConfig.Init(basePath);
            var apiBaseUrl = AppConfig.ObtenerBaseUrlApi();

            Application.Run(new MainForm(apiBaseUrl));
        }
    }
}