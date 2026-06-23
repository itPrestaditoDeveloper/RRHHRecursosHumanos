using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.AumentoSalarial
{
    public class VerInfoEmpleadoParaAumentoViewModel
    {
        public DateTime FechaContratacion { get; set; }
        public string Puesto { get; set; }
        public decimal SueldoBase { get; set; }
        public string TipoContrato { get; set; }
        public string TipoPlanilla { get; set; }
    }
}