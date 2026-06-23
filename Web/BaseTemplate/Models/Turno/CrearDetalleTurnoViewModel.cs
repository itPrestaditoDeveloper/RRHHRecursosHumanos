using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Turno
{
    public class CrearDetalleTurnoViewModel
    {
        public int Pk_IdDetalleTurno { get; set; }
        public int Fk_IdTurno { get; set; }
        public System.TimeSpan InicioHoraExtra { get; set; }
        public System.TimeSpan FinalHoraExtra { get; set; }
        public string Descripción { get; set; }
        public Nullable<decimal> Porcentaje { get; set; }
        public Nullable<decimal> MontoPermanente { get; set; }
        public Nullable<decimal> MontoTemporal { get; set; }

        public List<int> ListaDias { get; set; }
    }
}