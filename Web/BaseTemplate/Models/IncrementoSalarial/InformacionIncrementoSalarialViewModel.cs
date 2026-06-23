using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.IncrementoSalarial
{
    public class InformacionIncrementoSalarialViewModel
    {
        public string Nombre { get; set; }
        public DateTime FechaIncremento { get; set; }
        public decimal Monto { get; set; }
        public string MontoCadena { get; set; }
        public string Motivo { get; set; }
        public string DetalleMotivo { get; set; }
    }
}