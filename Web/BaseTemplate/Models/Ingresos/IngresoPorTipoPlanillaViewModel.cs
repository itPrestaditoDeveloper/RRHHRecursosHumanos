using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Ingresos
{
    public class IngresoPorTipoPlanillaViewModel
    {
        public int IdIngresoPorTipoPlanilla { get; set; }
        public int IdTipoPlanilla { get; set; }
        public DateTime FechaFinal { get; set; }
        public bool P1 { get; set; }
        public bool P2 { get; set; }
        public bool P3 { get; set; }
        public bool P4 { get; set; }
        public bool P5 { get; set; }
        public int TotalPlanillasAlMes { get; set; }
        public int Recurrencia { get; set; }
        public bool EstadoIngresoPorTipoPlanilla { get; set; }
        public List<ContPlanilla> NumeroPlanilla { get; set; }
    }

    public class ContPlanilla
    {
        public int Posicion { get; set; }
        public bool Estado { get; set; }
    }
}