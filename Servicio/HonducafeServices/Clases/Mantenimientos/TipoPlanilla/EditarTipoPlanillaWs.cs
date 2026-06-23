using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoPlanilla
{
    public class EditarTipoPlanillaWs:CrearTipoPlanillaWs
    {
        public int idTipoPlanilla { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoTipoPlanilla { get; set; }
    }
}