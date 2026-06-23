using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Documento
{
    public class ListarDocumentoWs
    {
        public int Pk_IdDocumento { get; set; }
        public string Descripcion { get; set; }
        public bool EstadoDocumentos { get; set; }
    }
}