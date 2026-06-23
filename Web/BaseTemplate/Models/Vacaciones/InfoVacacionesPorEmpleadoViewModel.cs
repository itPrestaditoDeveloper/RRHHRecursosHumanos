using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Vacaciones
{
    public class InfoVacacionesPorEmpleadoViewModel
    {
        public int IdEmpleado { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int DiasLaborales { get; set; }
        public decimal AniosLaborales { get; set; }
        public int DiasVacacionesTomados { get; set; }
        public int DiasDeVacacionesDisponibles { get; set; }
        public decimal DiasDeVacacionesProporcionales { get; set; }
        public decimal SalarioBase { get; set; }
        public decimal SalarioPromedio { get; set; }
        public string ValueSelect { get; set; }
    }
}