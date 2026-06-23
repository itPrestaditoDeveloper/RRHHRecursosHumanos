using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class DocumentosPorPersonaWs
    {
        public int IdDocumentosPorPersona { get; set; }
        public int IdDocumento { get; set; }
        public string Descripcion { get; set; }
        public byte[] Adjunto { get; set; }
        public string CreadoPor { get; set; }
        public bool EstadoDocumentosPorPersonaWs { get; set; }
    }
}