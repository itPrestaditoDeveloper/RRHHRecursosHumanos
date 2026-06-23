using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class DocumentosPorPersonaViewModel
    {
        public int IdDocumentosPorPersona { get; set; }
        public int IdDocumento { get; set; }
        public int IdPersona { get; set; }
        public string Descripcion { get; set; }
        public HttpPostedFileBase DocumentoAdjunto { get; set; }
        public string Imagen { get; set; }
        public bool EstadoDocumento { get; set; }
        public string NombreArchivo { get; set; }

    }
}