namespace pruebas1.Components.DTOs
{
    public class PermisoAutoevaluacionDTO
    {
        public string ClavePuesto { get; set; } = string.Empty;
        public string Puesto { get; set; } = string.Empty;
        public bool Visualizar { get; set; }
        public bool Modificar { get; set; }
        public bool Cargar { get; set; }
        public bool Eliminar { get; set; }
    }

    public class UpsertPermisoAutoevaluacionDTO
    {
        public string ClavePuesto { get; set; } = string.Empty;
        public bool Visualizar { get; set; }
        public bool Modificar { get; set; }
        public bool Cargar { get; set; }
        public bool Eliminar { get; set; }
    }
}