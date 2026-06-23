using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class FamiliaresPorPersonaWs
    {
        public int IdFamiliaresPorPersona { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public int IdParentesco { get; set; }
        public string Parentesco { get; set; }
        public string CreadoPor { get; set; }
        public bool EstadoFamiliaresPorPersonaWs { get; set; }
    }
}