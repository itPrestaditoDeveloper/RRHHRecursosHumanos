using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Prestamo
{
    public class RptSolicitudPrestamoModel
    {
        public DateTime FechaSolicitud { get; set; }
        public string NombreEmpleado { get; set; }
        public string NumeroIdentidad { get; set; }
        public int CodEmpleado { get; set; }
        public string PuestoEmpleado { get; set; }
        public decimal MontoPrestamo { get; set; }
        public decimal SalarioDevengado { get; set; }
        public string MotivoPrestamo { get; set; }
    }
}