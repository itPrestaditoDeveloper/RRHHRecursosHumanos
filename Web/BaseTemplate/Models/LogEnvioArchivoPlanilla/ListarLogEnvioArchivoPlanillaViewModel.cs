using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.LogEnvioArchivoPlanilla
{
    public class ListarLogEnvioArchivoPlanillaViewModel
    {
        public int Pk_IdLogEnvioArchivo { get; set; }
        public byte[] ArchivoEnviado { get; set; }
        public string NombreArchivoEnviado { get; set; }
        public System.DateTime FechaEnvioArchivo { get; set; }
        public string EnviadoPor { get; set; }
        public int Fk_IdPlanilla { get; set; }
        public string DescripcionPlanilla { get; set; }
        public string CorrelativoPlanilla { get; set; }
        public int NumeroPlan { get; set; }
        public byte[] ArchivoRespuesta { get; set; }
        public string NombreArchivoRespuesta { get; set; }
        public Nullable<System.DateTime> FechaRecibidoArchivoRespuesta { get; set; }
        public int NumeroEnvio { get; set; }
    }
}