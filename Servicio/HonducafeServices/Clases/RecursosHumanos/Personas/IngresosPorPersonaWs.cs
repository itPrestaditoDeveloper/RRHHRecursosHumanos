using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class IngresosPorPersonaWs
    {
        public int IdIngresosPorPersona { get; set; }
        public int IdIngreso { get; set; }
        public string Descripcion { get; set; }
        public string Leyenda { get; set; }
        public string CreadoPor { get; set; }
        public bool EstadoIngresosPorPersonaWs { get; set; }
    }
}