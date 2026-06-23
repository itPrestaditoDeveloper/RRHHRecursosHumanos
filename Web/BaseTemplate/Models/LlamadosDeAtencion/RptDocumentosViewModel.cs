using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.LlamadosDeAtencion
{
    public class RptDocumentosViewModel
    {
        public byte[] Documento { get; set; }
        public string Descripcion { get; set; }
        public int IdDocumento { get; set; }
    }
}