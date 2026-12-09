using Velopack;

namespace pruebas1.Servicios
{
    public class Updater
    {
        public static async Task<bool> CheckForUpdates()
        {
            try
            {
                var mgr = new UpdateManager("https://redgm.site:9096/AgendaGM");

                var update = await mgr.CheckForUpdatesAsync();
                if (update == null)
                    return false;

                var version = update.TargetFullRelease.Version.ToString();
                var pagina = Application.Current!.MainPage!;

                // 1. Aviso con un solo botón
                await MainThread.InvokeOnMainThreadAsync(() =>
                    pagina.DisplayAlert(
                        "Actualización disponible",
                        $"Hay una nueva versión de Agenda GM ({version}).\nAl aceptar se descargará y la app se reiniciará.",
                        "Aceptar"));

                // 2. Pantalla de descarga con la versión y barra de progreso
                var texto = new Label
                {
                    Text = $"Descargando versión {version}... 0 %",
                    HorizontalOptions = LayoutOptions.Center
                };
                var barra = new ProgressBar { Progress = 0, WidthRequest = 400 };
                var pantalla = new ContentPage
                {
                    BackgroundColor = Colors.White,
                    Content = new VerticalStackLayout
                    {
                        Spacing = 16,
                        VerticalOptions = LayoutOptions.Center,
                        HorizontalOptions = LayoutOptions.Center,
                        Children =
                        {
                            new Label
                            {
                                Text = "Actualizando Agenda GM",
                                FontSize = 22,
                                FontAttributes = FontAttributes.Bold,
                                HorizontalOptions = LayoutOptions.Center
                            },
                            texto,
                            barra
                        }
                    }
                };

                await MainThread.InvokeOnMainThreadAsync(() =>
                    pagina.Navigation.PushModalAsync(pantalla, false));

                try
                {
                    await mgr.DownloadUpdatesAsync(update, p =>
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            barra.Progress = p / 100.0;
                            texto.Text = $"Descargando versión {version}... {p} %";
                        }));
                }
                catch (Exception ex)
                {
                    // Si falla la descarga se quita la pantalla para que no se quede bloqueada
                    await MainThread.InvokeOnMainThreadAsync(async () =>
                    {
                        await pagina.Navigation.PopModalAsync(false);
                        await pagina.DisplayAlert(
                            "Actualización",
                            $"No se pudo descargar la versión {version}. Se intentará de nuevo la próxima vez que abras la app.\n\n{ex.Message}",
                            "Aceptar");
                    });
                    return false;
                }

                // 3. Cierra, instala y vuelve a abrir con la nueva versión
                await MainThread.InvokeOnMainThreadAsync(() =>
                    texto.Text = $"Instalando versión {version}...");

                mgr.ApplyUpdatesAndRestart(update.TargetFullRelease);
                return true;
            }
            catch (Velopack.Exceptions.NotInstalledException)
            {
                // Corriendo desde Visual Studio (no instalada con Velopack)
                return false;
            }
        }
    }
}