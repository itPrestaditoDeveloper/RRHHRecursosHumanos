using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class DeduccionesPorPersonaWs
    {
        public int IdDeduccionesPorPersona { get; set; }
        public int IdDeduccion { get; set; }
        public string Descripcion { get; set; }
        public string Leyenda { get; set; }
        public bool EsAcumulativo { get; set; }
        public string CreadoPor { get; set; }
        public bool EstadoDeduccionesPorPersonaWs { get; set; }
    }
}