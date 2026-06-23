using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Demanda
{
    public class VerInfoEmpleadoViewModel
    {
        public DateTime FechaContratacion { get; set; }
        public string Puesto { get; set; }
        public decimal SueldoBase { get; set; }
        public string TipoContrato { get; set; }
        public string  TipoPlanilla { get; set; }
    }
}