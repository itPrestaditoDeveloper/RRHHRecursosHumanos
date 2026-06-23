using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.ConfiguracionHorasExtras
{
    
    public class CrearConfiguracionHorasExtrasWs
    {
        public string Descripcion { get; set; }
        public string Leyenda { get; set; }
        public string Usuario { get; set; }
        public int IdTurno { get; set; }
        public decimal PorcentajeAplicar { get; set; }
        public int MaxHoras { get; set; }
    }
}