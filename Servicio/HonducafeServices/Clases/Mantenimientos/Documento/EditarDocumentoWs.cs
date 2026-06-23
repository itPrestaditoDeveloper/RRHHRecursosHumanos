using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Documento
{
    public class EditarDocumentoWs:CrearDocumentoWs
    {
        public int Pk_IdDocumento { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoDocumentos { get; set; }
    }
}