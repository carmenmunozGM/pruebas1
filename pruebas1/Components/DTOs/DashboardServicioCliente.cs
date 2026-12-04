
namespace pruebas1.Components.DTOs
{
    public class DashboardServicioClienteDto
    {
        public ResumenServicioClienteDto Resumen { get; set; } = new();

        public List<ServicioClienteDto> Servicios { get; set; } = new();

        public List<EmpresaServicioClienteDto> Empresas { get; set; } = new();

        public List<AreaServicioClienteDto> Areas { get; set; } = new();

        public List<EmpleadoServicioClienteDto> Empleados { get; set; } = new();
    }

    public class FiltroDashboardServicioClienteDto
    {
        public int? Anio { get; set; }
        public int? PeriodoDesde { get; set; }
        public int? PeriodoHasta { get; set; }
        public string? IdArea { get; set; }
        public int? IdPersonal { get; set; }
    }

    public class ResumenServicioClienteDto
    {
        public decimal HorasPlaneadas { get; set; }
        public decimal HorasReales { get; set; }
        public decimal DesviacionHoras { get; set; }
        public decimal Desviacion { get; set; }
        public int Reprogramaciones { get; set; }
    }

    public class ServicioClienteDto
    {
        public int IdServicio { get; set; }
        public string Servicio { get; set; } = string.Empty;
        public decimal Planeadas { get; set; }
        public decimal Reales { get; set; }
    }

    public class EmpresaServicioClienteDto
    {
        public string Empresa { get; set; } = string.Empty;
        public decimal HorasPlaneadas { get; set; }
        public decimal HorasReales { get; set; }
    }

    public class AreaServicioClienteDto
    {
        public int IdArea { get; set; }
        public string Area { get; set; } = string.Empty;
        public decimal HorasPlaneadas { get; set; }
        public decimal HorasReales { get; set; }
        public decimal DesviacionHoras { get; set; }
        public int Reprogramaciones { get; set; }
    }

    public class EmpleadoServicioClienteDto
    {
        public string ClavePersonal { get; set; } = string.Empty;
        public string Empleado { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public decimal HorasTotales { get; set; }
        public int TotalActividades { get; set; }
    }
}
