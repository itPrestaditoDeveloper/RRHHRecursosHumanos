using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class EnfermedadesPorPersonaViewModel
    {
        public string TipoSangre { get; set; }
        public bool PadeceAlergia { get; set; }
        public string Alergia { get; set; }
        public bool PadeceEnfermedad { get; set; }
        public string Enfermedad { get; set; }
    }
}