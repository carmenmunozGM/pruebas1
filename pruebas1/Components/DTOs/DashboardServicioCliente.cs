
using System.Collections.Generic;

namespace pruebas1.Components.DTOs
{
    // =============================================
    // DASHBOARD COMPLETO
    // =============================================

    public class DashboardServicioClienteDto
    {
        public ResumenServicioClienteDto Resumen { get; set; } = new();

        public List<ServicioClienteDto> Servicios { get; set; } = new();

        public List<EmpresaServicioClienteDto> Empresas { get; set; } = new();

        public List<AreaServicioClienteDto> Areas { get; set; } = new();

        public List<EmpleadoServicioClienteDto> Empleados { get; set; } = new();
    }

    // =============================================
    // FILTROS
    // =============================================

    public class FiltroDashboardServicioClienteDto
    {
        public int? Anio { get; set; }
        public int? PeriodoDesde { get; set; }
        public int? PeriodoHasta { get; set; }
        public string? IdArea { get; set; }
        public int? IdPersonal { get; set; }
    }

    // =============================================
    // 1. RESUMEN
    // =============================================

    public class ResumenServicioClienteDto
    {
        public decimal HorasPlaneadas { get; set; }
        public decimal HorasReales { get; set; }
        public decimal DesviacionHoras { get; set; }
        public decimal Desviacion { get; set; }
        public int Reprogramaciones { get; set; }
    }

    // =============================================
    // 2. SERVICIOS
    // =============================================

    public class ServicioClienteDto
    {
        public int IdServicio { get; set; }
        public string Servicio { get; set; } = string.Empty;
        public decimal Planeadas { get; set; }
        public decimal Reales { get; set; }
    }

    // =============================================
    // 3. EMPRESAS
    // =============================================

    public class EmpresaServicioClienteDto
    {
        public string Empresa { get; set; } = string.Empty;
        public decimal HorasPlaneadas { get; set; }
        public decimal HorasReales { get; set; }
    }

    // =============================================
    // 4. AREAS
    // =============================================

    public class AreaServicioClienteDto
    {
        public int IdArea { get; set; }
        public string Area { get; set; } = string.Empty;
        public decimal HorasPlaneadas { get; set; }
        public decimal HorasReales { get; set; }
        public decimal DesviacionHoras { get; set; }
        public int Reprogramaciones { get; set; }
    }

    // =============================================
    // 5. EMPLEADOS
    // =============================================

    public class EmpleadoServicioClienteDto
    {
        public string ClavePersonal { get; set; } = string.Empty;
        public string Empleado { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public decimal HorasTotales { get; set; }
        public int TotalActividades { get; set; }
    }
}
