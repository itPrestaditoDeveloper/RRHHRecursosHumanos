using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestamo
{
    public class RptEstadoPrestamoViewModel
    {
        public string Empleado { get; set; }
        public int CodigoEmpleado { get; set; }
        public decimal TotalMonto { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public decimal Interes { get; set; }
        public decimal TotalPagar { get; set; }

        public int NumeroCuota { get; set; }
        public decimal MontoCuota { get; set; }
        public DateTime FechaPago { get; set; }
        public string TipoCuota { get; set; }
        public string Observaciones { get; set; }
    }
}