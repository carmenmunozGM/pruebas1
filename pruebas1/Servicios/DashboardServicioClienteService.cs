
using pruebas1.Components.DTOs;
using System.Globalization;
using System.Net.Http.Json;

namespace pruebas1.Servicios
{
    public class DashboardServicioClienteService
    {
        private readonly HttpClient _http;

        // Ruta base EXACTA de Swagger
        private const string RutaBase =
            "/dashboardservicioclinete/dashboard-servicio-cliente";

        public DashboardServicioClienteService(HttpClient http)
        {
            _http = http;
        }

        // =============================================
        // OBTENER TODO EL DASHBOARD
        // =============================================

        public async Task<DashboardServicioClienteDto> ObtenerDashboardAsync(
            FiltroDashboardServicioClienteDto filtros)
        {
            string query = ConstruirQuery(filtros);

            // 1. RESUMEN GENERAL
            var resumenTask =
                _http.GetFromJsonAsync<ResumenServicioClienteDto>(
                    $"{RutaBase}/resumen{query}");

            // 2. SERVICIOS
            var serviciosTask =
                _http.GetFromJsonAsync<List<ServicioClienteDto>>(
                    $"{RutaBase}/servicios{query}");

            // 3. EMPRESAS
            var empresasTask =
                _http.GetFromJsonAsync<List<EmpresaServicioClienteDto>>(
                    $"{RutaBase}/empresas{query}");

            // 4. AREAS
            var areasTask =
                _http.GetFromJsonAsync<List<AreaServicioClienteDto>>(
                    $"{RutaBase}/areas{query}");

            // 5. EMPLEADOS
            var empleadosTask =
                _http.GetFromJsonAsync<List<EmpleadoServicioClienteDto>>(
                    $"{RutaBase}/empleados{query}");

            // Ejecutar las cinco peticiones
            await Task.WhenAll(
                resumenTask,
                serviciosTask,
                empresasTask,
                areasTask,
                empleadosTask
            );

            // Construir el resultado completo
            return new DashboardServicioClienteDto
            {
                Resumen =
                    await resumenTask
                    ?? new ResumenServicioClienteDto(),

                Servicios =
                    await serviciosTask
                    ?? new List<ServicioClienteDto>(),

                Empresas =
                    await empresasTask
                    ?? new List<EmpresaServicioClienteDto>(),

                Areas =
                    await areasTask
                    ?? new List<AreaServicioClienteDto>(),

                Empleados =
                    await empleadosTask
                    ?? new List<EmpleadoServicioClienteDto>()
            };
        }

        // =============================================
        // CONSTRUIR PARAMETROS DE FILTRADO
        // =============================================

        private static string ConstruirQuery(
            FiltroDashboardServicioClienteDto filtros)
        {
            var parametros = new List<string>();

            AgregarParametro(
                parametros,
                "anio",
                filtros.Anio?.ToString(CultureInfo.InvariantCulture)
            );

            AgregarParametro(
                parametros,
                "periodoDesde",
                filtros.PeriodoDesde?.ToString(CultureInfo.InvariantCulture)
            );

            AgregarParametro(
                parametros,
                "periodoHasta",
                filtros.PeriodoHasta?.ToString(CultureInfo.InvariantCulture)
            );

            AgregarParametro(
                parametros,
                "idArea",
                filtros.IdArea
            );

            AgregarParametro(
                parametros,
                "idPersonal",
                filtros.IdPersonal?.ToString(CultureInfo.InvariantCulture)
            );

            return parametros.Count == 0
                ? string.Empty
                : "?" + string.Join("&", parametros);
        }

        // =============================================
        // AGREGAR PARAMETROS INDIVIDUALES
        // =============================================

        private static void AgregarParametro(
            List<string> parametros,
            string nombre,
            string? valor)
        {
            if (!string.IsNullOrWhiteSpace(valor))
            {
                parametros.Add(
                    $"{Uri.EscapeDataString(nombre)}=" +
                    $"{Uri.EscapeDataString(valor)}"
                );
            }
        }
    }
}
