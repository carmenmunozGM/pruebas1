using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pruebas1.Components.DTOs
{
    public class BloqueAutoevaluacionDTO
    {
        public int IdBloque { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public List<ActividadBloqueDTO> Actividades { get; set; } = new();

        public BloqueAutoevaluacionDTO Clonar() => new()
        {
            IdBloque = IdBloque,
            Nombre = Nombre,
            Actividades = Actividades.Select(a => new ActividadBloqueDTO
            {
                IdActividad = a.IdActividad,
                Descripcion = a.Descripcion,
                Periodicidad = a.Periodicidad
            }).ToList()
        };
    }
    public class ActividadBloqueDTO
    {
        public int IdActividad { get; set; }  // 0 = actividad nueva
        public string Descripcion { get; set; } = string.Empty;

        public string Periodicidad { get; set; } = "Eventual"; 
    }
}
