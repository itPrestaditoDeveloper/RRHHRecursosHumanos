using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class DetalleCompuestoWs
    {
        public string Puesto { get; set; }
        public string Turno { get; set; }
        public string TipoContrato { get; set; }
        public string TipoPlanilla { get; set; }
        public DateTime FechaContratacion { get; set; }
        public DateTime FechaFinalContratacion { get; set; }
        public decimal SueldoBase { get; set; }
        public bool Contratado { get; set; }
        public bool ConPrestamo { get; set; }
        public bool ConDemanda { get; set; }
        public List<NivelEducativoPorPersonaWs> NivelesEducativos { get; set; }
        public List<FamiliaresPorPersonaWs> Familiares { get; set; }
        public List<AntecedentesPorPersonaWs> Antecedentes { get; set; }
        public List<ParientesPorPersonaWs> Parientes { get; set; }
        public List<ReferenciaPorPersonaWs> Referencias { get; set; }
        public List<DeduccionesPorPersonaWs> Deducciones { get; set; }
        public List<IngresosPorPersonaWs> Ingresos { get; set; }

        public List<DocumentosPorPersonaWs> Documentos { get; set; }
        public List<IdiomasPorPersonaWs> Idiomas { get; set; }
    }
}