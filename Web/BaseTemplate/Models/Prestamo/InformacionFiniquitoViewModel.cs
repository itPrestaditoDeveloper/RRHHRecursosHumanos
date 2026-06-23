using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestamo
{
    public class InformacionFiniquitoViewModel
    {
        public string Empleado { get; set; }
        public string Identidad { get; set; }
        public string CantidadCadena { get; set; }
        public decimal Cantidad { get; set; }
        public string Concepto { get; set; }
    }
}