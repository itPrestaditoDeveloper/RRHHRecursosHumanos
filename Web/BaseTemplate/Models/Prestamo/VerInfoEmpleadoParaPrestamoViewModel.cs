using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestamo
{
    public class VerInfoEmpleadoParaPrestamoViewModel
    {
        public DateTime FechaContratacion { get; set; }
        public string Puesto { get; set; }
        public decimal SueldoBase { get; set; }
        public decimal TotalPrestaciones { get; set; }
        public decimal TotalSaldosPendientesDeOtrosPrestamos { get; set; }
        public string TipoContrato { get; set; }
    }
}