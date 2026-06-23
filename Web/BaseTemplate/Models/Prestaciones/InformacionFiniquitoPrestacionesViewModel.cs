using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestaciones
{
    public class InformacionFiniquitoPrestacionesViewModel
    {
        public string Empleado { get; set; }
        public string Identidad { get; set; }
        public string CantidadCadena { get; set; }
        public decimal Cantidad { get; set; }
        public string Concepto { get; set; }
        public DateTime Fecha { get; set; }
        public string DetalleFecha { get; set; }
        public string DetalleDerechos { get; set; }
        public string  DetalleDeducciones { get; set; }
    }
}