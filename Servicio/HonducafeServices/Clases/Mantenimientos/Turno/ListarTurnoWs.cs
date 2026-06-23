using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Turno
{
    public class ListarTurnoWs
    {
        public int Pk_IdTurno { get; set; }
        public string Descripcion { get; set; }
        public bool EstadoTurno { get; set; }
        public System.TimeSpan HoraEntrada { get; set; }
        public System.TimeSpan HoraSalida { get; set; }
    }
}