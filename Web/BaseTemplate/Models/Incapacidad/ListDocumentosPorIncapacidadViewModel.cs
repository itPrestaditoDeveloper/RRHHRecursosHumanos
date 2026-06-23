using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Incapacidad
{
    public class ListDocumentosPorIncapacidadViewModel
    {
        public int IdDocumentosPorIncapacidad { get; set; }
        public HttpPostedFileBase File { get; set; }
        public string SerieDocumento { get; set; }
        public bool Estado { get; set; }
        public string Descripcion { get; set; }
        public string Download { get; set; }
        public string Base64 { get; set; }
    }
}