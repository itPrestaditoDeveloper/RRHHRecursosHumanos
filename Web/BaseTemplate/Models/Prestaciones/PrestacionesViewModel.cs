using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestaciones
{
    public class PrestacionesViewModel
    {
        public DateTime Fecha { get; set; }
        public int IdEmpleado { get; set; }

        public string NombreEmpleado { get; set; }

        public string Puesto { get; set; }
        public string Area { get; set; }
        public string TipoPlanilla { get; set; }
        public string TipoContrato { get; set; }

        public int IdTipoRenuncia { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaSalida { get; set; }

        public decimal AniosLaborados { get; set; }
        public int DiasLaborados { get; set; }

        public decimal SueldoBase { get; set; }
        public decimal SueldoDiario { get; set; }

        public decimal SueldoPromedio { get; set; }
        public decimal SueldoPromedioDiario { get; set; }

        public decimal SueldoPromedioExtra { get; set; }
        public decimal SueldoPromedioExtraDiario { get; set; }

        public decimal SueldoPromedioMinisterio { get; set; }
        public decimal SueldoPromedioMinisterioDiario { get; set; }


    }
}