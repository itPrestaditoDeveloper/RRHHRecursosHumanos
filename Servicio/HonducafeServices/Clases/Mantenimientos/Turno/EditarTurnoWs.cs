using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Turno
{
    public class EditarTurnoWs:CrearTurnoWs
    {
        public int Pk_IdTurno { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoTurno { get; set; }
    }
}