using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestaciones
{
    public class RptFiniquitoPrestacionesViewModel
    {
        public string Empleado { get; set; }
        public string Identidad { get; set; }
        public decimal Cantidad { get; set; }
        public string CantidadLempiras { get; set; }
        public DateTime Fecha { get; set; }
    }
}