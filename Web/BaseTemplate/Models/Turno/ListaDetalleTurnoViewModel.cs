using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Turno
{
    public class ListaDetalleTurnoViewModel : CrearDetalleTurnoViewModel
    {
        public DateTime FechaHoraExtra { get; set; }
        public int Fk_IdDetalleTurnoPorDia { get; set; }
        public int IndiceDia { get; set; }

        public int CantHorasExtras { get; set; }
    }
}