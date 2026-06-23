using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class ParientesPorPersonaWs
    {
        public int IdParientesPorPersona { get; set; }
        public int IdPariente { get; set; }
        public string Nombre { get; set; }
        public string CreadoPor { get; set; }
        public int IdParentesco { get; set; }
        public string Parentesco { get; set; }
        public bool EstadoParientesPorPersonaWs { get; set; }
    }
}