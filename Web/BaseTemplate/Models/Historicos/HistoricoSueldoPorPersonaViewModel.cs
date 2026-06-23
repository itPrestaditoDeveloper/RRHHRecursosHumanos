using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Historicos
{
    public class HistoricoSueldoPorPersonaViewModel
    {
        public string Persona { get; set; }
        public string TipoPlanilla { get; set; }
        public decimal MontoPorHora { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPlanilla { get; set; }
        public DateTime FechaModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string CreadoPor { get; set; }
        public string ModificadoPor { get; set; }
        public bool EstadoHistoricoSueldoPorPesona { get; set; }
        public decimal SueldoAnterior { get; set; }
    }
}