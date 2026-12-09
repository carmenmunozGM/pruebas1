using Microsoft.UI.Xaml;
using pruebas1.Servicios;
using Velopack;

namespace pruebas1.WinUI
{
    public partial class App : MauiWinUIApplication
    {
        public App()
        {
            VelopackApp.Build().Run();
            this.InitializeComponent();
        }

        protected override MauiApp CreateMauiApp()
        {
            var app = MauiProgram.CreateMauiApp();

            _ = Task.Run(async () =>
            {
                await Task.Delay(3000); // deja que la ventana cargue antes de mostrar el aviso
                try
                {
                    await Updater.CheckForUpdates();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[Updater] {ex.Message}");
                }
            });

            return app;
        }
    }
}