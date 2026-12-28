using pruebas1.Components.DTOs;
using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace pruebas1.Servicios
{
    public class ArchivoPermanenteService
    {
        private readonly HttpClient _http;

        public ArchivoPermanenteService(HttpClient http)
        {
            _http = http;
        }

        public string UrlBase => _http.BaseAddress!.ToString().TrimEnd('/');

        #region Sincronización

        public async Task<bool> InicializarEstructura()
        {
            var response = await _http.PostAsync("/archivoPermanente/archivo-permanente/inicializar", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> SincronizarDesdeSharePoint()
        {
            var response = await _http.PostAsync("/archivoPermanente/archivo-permanente/sincronizar", null);
            return response.IsSuccessStatusCode;
        }

        #endregion

        #region Árbol

        public async Task<List<ArchivoPermanenteNodoDTO>> ObtenerArbol(
            string tipoUbicacion = "PERMANENTE",
            string? estado = null)
        {
            var url =
                "/archivoPermanente/archivo-permanente/arbol" +
                $"?tipoUbicacion={Uri.EscapeDataString(tipoUbicacion)}" +
                $"&estado={Uri.EscapeDataString(estado ?? "")}";

            return await _http.GetFromJsonAsync<List<ArchivoPermanenteNodoDTO>>(url)
                ?? new List<ArchivoPermanenteNodoDTO>();
        }

        #endregion

        #region Carpetas

        public async Task<bool> CrearCarpeta(CrearCarpetaDTO dto)
        {
            var response = await _http.PostAsJsonAsync(
                "/archivoPermanente/archivo-permanente/carpeta",
                dto);

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> EliminarCarpeta(int idUbicacion)
        {
            var response = await _http.DeleteAsync(
                $"/archivoPermanente/archivo-permanente/carpeta/{idUbicacion}");

            return response.IsSuccessStatusCode;
        }

        #endregion

        #region Archivos

        public async Task SubirArchivoAsync(ArchivoPermanenteCrearDTO dto)
        {
            using var content = new MultipartFormDataContent();

            // --- DEBUG EN EL FRONT-END ---
            Debug.WriteLine("=== DEBUG SUBIDA DE ARCHIVOS ===");
            Debug.WriteLine($"IdCarpetaPadre enviado: '{dto.IdCarpetaPadre}'");
            Debug.WriteLine($"NombreCarpeta enviado: '{dto.NombreCarpeta}'");

            content.Add(new StringContent(dto.IdCarpetaPadre ?? string.Empty), nameof(dto.IdCarpetaPadre));

            if (!string.IsNullOrEmpty(dto.NombreCarpeta))
            {
                content.Add(new StringContent(dto.NombreCarpeta), nameof(dto.NombreCarpeta));
            }

            if (dto.Archivos != null)
            {
                const long TAMANO_MAXIMO_ARCHIVO = 75 * 1024 * 1024; // 75 MB

                foreach (var archivo in dto.Archivos)
                {
                    Debug.WriteLine($"Archivo adjunto: {archivo.Name} ({archivo.Size} bytes, tipo: {archivo.ContentType})");

                    if (archivo.Size > TAMANO_MAXIMO_ARCHIVO)
                    {
                        throw new Exception(
                            $"El archivo '{archivo.Name}' supera el tamaño máximo permitido de 75 MB.");
                    }

                    if (!archivo.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new Exception(
                            $"El archivo '{archivo.Name}' no es un PDF.");
                    }

                    var stream = archivo.OpenReadStream(TAMANO_MAXIMO_ARCHIVO);

                    var streamContent = new StreamContent(stream);

                    streamContent.Headers.ContentType =
                        new MediaTypeHeaderValue("application/pdf");

                    content.Add(streamContent, "Archivos", archivo.Name);
                }
            }
            else
            {
                Debug.WriteLine("⚠️ Alerta: dto.Archivos viene nulo o vacío.");
            }

            Debug.WriteLine($"URL de destino: {_http.BaseAddress}archivoPermanente/archivo-permanente/subir");
            Debug.WriteLine("================================");
            // -----------------------------

            try
            {
                var response = await _http.PostAsync(
                    "/archivoPermanente/archivo-permanente/subir",
                    content);

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    throw new Exception(error);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());

                if (ex.InnerException != null)
                    Debug.WriteLine("INNER: " + ex.InnerException);

                throw;
            }

        }

        public async Task<Stream?> DescargarArchivo(int idArchivo)
        {
            var response = await _http.GetAsync(
                $"/archivoPermanente/archivo-permanente/descargar/{idArchivo}");

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsStreamAsync();
        }

        public async Task<bool> EliminarArchivo(int idArchivo)
        {
            var response = await _http.DeleteAsync(
                $"/archivoPermanente/archivo-permanente/archivo/{idArchivo}");

            return response.IsSuccessStatusCode;
        }

        public async Task<bool> MoverArchivo(int idArchivo, int idUbicacionDestino)
        {
            var response = await _http.PutAsync(
                $"/archivoPermanente/archivo-permanente/mover?idArchivo={idArchivo}&idUbicacionDestino={idUbicacionDestino}",
                null);

            return response.IsSuccessStatusCode;
        }

        public string ObtenerUrlDescarga(int idArchivo)
        {
            return $"{UrlBase}/archivoPermanente/archivo-permanente/descargar/{idArchivo}";
        }
        #endregion

        #region Ubicaciones
        public async Task<List<UbicacionDTO>> ObtenerUbicaciones()
        {
            return await _http.GetFromJsonAsync<List<UbicacionDTO>>(
                "/archivoPermanente/archivo-permanente/ubicaciones")
                ?? new List<UbicacionDTO>();
        }
        #endregion

        #region Permisos

        /// <summary>
        /// Obtiene los permisos del usuario logueado en base a su token.
        /// </summary>
        public async Task<PermisosArchivoDTO> ObtenerMisPermisos()
        {
            return await _http.GetFromJsonAsync<PermisosArchivoDTO>(
                "/permisosAP/mis-permisos")
                ?? new PermisosArchivoDTO { Cargar = false, Visualizar = false, Descargar = false };
        }

        /// <summary>
        /// Inserta o actualiza los permisos de un puesto específico.
        /// </summary>
        public async Task<bool> UpsertPermisos(UpsertPermisosDTO dto)
        {
            var response = await _http.PutAsJsonAsync(
                "/permisosAP/upsert",
                dto);

            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Obtiene la lista general de todos los permisos configurados por puesto.
        /// </summary>
        public async Task<List<PermisosGeneralesDTO>> ObtenerTodosLosPermisos()
        {
            return await _http.GetFromJsonAsync<List<PermisosGeneralesDTO>>(
                "/permisosAP/todos")
                ?? new List<PermisosGeneralesDTO>();
        }

        #endregion

        public async Task<List<ArchivoPermanenteNodoDTO>> ObtenerEnProcesoBaja(
        string tipoUbicacion = "PERMANENTE")
        {
            var url = $"/archivoPermanente/archivo-permanente/en-proceso-baja?tipoUbicacion={Uri.EscapeDataString(tipoUbicacion)}";

            return await _http.GetFromJsonAsync<List<ArchivoPermanenteNodoDTO>>(url)
                   ?? new List<ArchivoPermanenteNodoDTO>();
        }
    }
}