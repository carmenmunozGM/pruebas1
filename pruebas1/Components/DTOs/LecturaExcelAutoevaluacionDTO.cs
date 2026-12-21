namespace pruebas1.Components.DTOs
{
    public class LecturaExcelAutoevaluacionDTO
    {
        public string Hoja { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public List<BloqueAutoevaluacionDTO> Bloques { get; set; } = new();
        public List<string> Errores { get; set; } = new();
        public List<string> Advertencias { get; set; } = new();
        public int TotalBloques { get; set; }
        public int TotalActividades { get; set; }
        public bool EsValido { get; set; }
    }
}