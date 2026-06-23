using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.LlamadosDeAtencion
{
    public class CrearLlamadosDeAtencionViewModel
    {
        public int IdLlamadoDeAtencion { get; set; }
        public int IdEmpleado { get; set; }
        public int IdTipoLlamadoAtencion { get; set; }
        public int IdNivelFalta { get; set; }
        public int DiasSuspension { get; set; }
        public string Motivo { get; set; }
        public string Observacion { get; set; }
        public DateTime FechaIncidente { get; set; }
        public DateTime FechaLlamadoAtencion { get; set; }
        public bool GoceSalario { get; set; }
        public DateTime? FechaInicialSuspension { get; set; }
        public DateTime? FechaRetorno { get; set; }

        public int CodEmpleado { get; set; }
        public string Empleado { get; set; }
        public string TipoLlamadaAtencion { get; set; }
        public string NivelDeFalta { get; set; }
        public DateTime FechaInicial { get; set; }
        public DateTime FechaFinal { get; set; }

        public bool Estado { get; set; }

        public List<HttpPostedFileBase> Documentos { get; set; }
        public List<RptDocumentosViewModel> DocumentosRpt { get; set; }
    }
}