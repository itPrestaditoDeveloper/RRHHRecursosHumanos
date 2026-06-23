using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class DocumentacionEmpleadoViewModel
    {
        public int IdPersona { get; set; }
        public string Nombre { get; set; }
        public int CodigoEmpleado { get; set; }
        public List<DocumentosPorPersonaViewModel> Documentos { get; set; }
    }
}