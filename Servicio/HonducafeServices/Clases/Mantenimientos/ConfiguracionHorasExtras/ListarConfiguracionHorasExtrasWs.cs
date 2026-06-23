using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.ConfiguracionHorasExtras
{
    public class ListarConfiguracionHorasExtrasWs
    {
        public int Pk_IdConfiguracionHorasExtras { get; set; }
        public string Descripcion { get; set; }
        public decimal PorcentajeAplicar { get; set; }
        public string Turno { get; set; }
        public int IdTurno { get; set; }
        public int MaxHoras { get; set; }
        public bool EstadoConfiguracionHorasExtras { get; set; }

    }
}