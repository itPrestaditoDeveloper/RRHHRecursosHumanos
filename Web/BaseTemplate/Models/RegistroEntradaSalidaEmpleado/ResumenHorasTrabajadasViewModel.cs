using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.RegistroEntradaSalidaEmpleado
{
    public class ResumenHorasTrabajadasViewModel
    {
        public int IdEmpleado { get; set; }
        public int CodEmpleado { get; set; }
        public string Empleado { get; set; }
        public int IdTurno { get; set; }
        public string NombreTurno { get; set; }
        public DateTime FechaHoraIngreso { get; set; }
        public DateTime FechaHoraSalida { get; set; }
        //public DateTime FechaHoraIngresoRedondeada { get; set; }
        //public DateTime FechaHoraSalidaRedondeada { get; set; }
        public string Observacion { get; set; }
        public bool EsValido { get; set; }
    }
}