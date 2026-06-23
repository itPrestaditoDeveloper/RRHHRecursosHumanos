using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.ResumenPagoHorasExtra
{
    public class ListarPagoHorasExtraViewModel : CrearPagoHorasExtraViewModel
    {
        public string NombreEmpleado { get; set; }
        public string NombreTurno { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public DateTime FechaSalida { get; set; }

        public int CodEmpleado { get; set; }
        public string TipoContrato { get; set; }
        public string TipoPlanilla { get; set; }

        public bool ConPagoExtraNormal { get; set; }

        public string Observacion { get; set; }

    }
}