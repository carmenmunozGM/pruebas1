
using pruebas1.Components.DTOs;
using System.Globalization;
using System.Net.Http.Json;

namespace pruebas1.Servicios
{
    public class DashboardServicioClienteService
    {
        private readonly HttpClient _http;

        private const string RutaBase =
            "/dashboardservicioclinete/dashboard-servicio-cliente";

        public DashboardServicioClienteService(HttpClient http)
        {
            _http = http;
        }

        // =============================================
        // CARGAR LOS CINCO BLOQUES
        // =============================================

        public async Task<DashboardServicioClienteDto> ObtenerDashboardAsync(
            FiltroDashboardServicioClienteDto filtros)
        {
            string query = ConstruirQuery(filtros);

            var resumenTask =
                ObtenerDatosAsync<ResumenServicioClienteDto>(
                    $"{RutaBase}/resumen{query}");

            var serviciosTask =
                ObtenerDatosAsync<List<ServicioClienteDto>>(
                    $"{RutaBase}/servicios{query}");

            var empresasTask =
                ObtenerDatosAsync<List<EmpresaServicioClienteDto>>(
                    $"{RutaBase}/empresas{query}");

            var areasTask =
                ObtenerDatosAsync<List<AreaServicioClienteDto>>(
                    $"{RutaBase}/areas{query}");

            var empleadosTask =
                ObtenerDatosAsync<List<EmpleadoServicioClienteDto>>(
                    $"{RutaBase}/empleados{query}");

            await Task.WhenAll(
                resumenTask,
                serviciosTask,
                empresasTask,
                areasTask,
                empleadosTask
            );

            return new DashboardServicioClienteDto
            {
                Resumen = await resumenTask
                    ?? new ResumenServicioClienteDto(),

                Servicios = await serviciosTask
                    ?? new List<ServicioClienteDto>(),

                Empresas = await empresasTask
                    ?? new List<EmpresaServicioClienteDto>(),

                Areas = await areasTask
                    ?? new List<AreaServicioClienteDto>(),

                Empleados = await empleadosTask
                    ?? new List<EmpleadoServicioClienteDto>()
            };
        }

        // =============================================
        // CONSULTAR API Y DIAGNOSTICAR ERRORES
        // =============================================

        private async Task<T?> ObtenerDatosAsync<T>(string ruta)
        {
            if (_http.BaseAddress == null)
            {
                throw new InvalidOperationException(
                    "HttpClient no tiene configurada una BaseAddress.");
            }

            var url = new Uri(_http.BaseAddress, ruta);

            using var respuesta = await _http.GetAsync(url);

            if (!respuesta.IsSuccessStatusCode)
            {
                string detalle =
                    await respuesta.Content.ReadAsStringAsync();

                throw new HttpRequestException(
                    $"Endpoint: {url}\n" +
                    $"Código HTTP: {(int)respuesta.StatusCode}\n" +
                    $"Estado: {respuesta.ReasonPhrase}\n" +
                    $"Detalle: {detalle}"
                );
            }

            return await respuesta.Content.ReadFromJsonAsync<T>();
        }

        // =============================================
        // CONSTRUIR FILTROS
        // =============================================

        private static string ConstruirQuery(
            FiltroDashboardServicioClienteDto filtros)
        {
            var parametros = new List<string>();

            AgregarParametro(
                parametros,
                "anio",
                filtros.Anio?.ToString(CultureInfo.InvariantCulture));

            AgregarParametro(
                parametros,
                "periodoDesde",
                filtros.PeriodoDesde?.ToString(CultureInfo.InvariantCulture));

            AgregarParametro(
                parametros,
                "periodoHasta",
                filtros.PeriodoHasta?.ToString(CultureInfo.InvariantCulture));

            AgregarParametro(
                parametros,
                "idArea",
                filtros.IdArea);

            AgregarParametro(
                parametros,
                "idPersonal",
                filtros.IdPersonal?.ToString(CultureInfo.InvariantCulture));

            return parametros.Count == 0
                ? string.Empty
                : "?" + string.Join("&", parametros);
        }

        private static void AgregarParametro(
            List<string> parametros,
            string nombre,
            string? valor)
        {
            if (!string.IsNullOrWhiteSpace(valor))
            {
                parametros.Add(
                    $"{Uri.EscapeDataString(nombre)}=" +
                    $"{Uri.EscapeDataString(valor)}");
            }
        }
    }
}
