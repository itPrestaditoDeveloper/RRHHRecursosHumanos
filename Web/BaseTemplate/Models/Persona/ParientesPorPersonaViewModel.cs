using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class ParientesPorPersonaViewModel
    {
        public int IdParientesPorPersona { get; set; }
        public int IdPariente { get; set; }
        public string Nombre { get; set; }
        public int IdParentesco { get; set; }
        public string Parentesco { get; set; }
    }
}