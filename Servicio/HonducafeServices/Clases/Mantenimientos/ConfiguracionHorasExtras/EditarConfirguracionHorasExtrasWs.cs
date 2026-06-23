using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.ConfiguracionHorasExtras
{
    public class EditarConfirguracionHorasExtrasWs:CrearConfiguracionHorasExtrasWs
    {
        public int Pk_IdConfiguracionHorasExtras { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoConfiguracionHorasExtras { get; set; }
    }
}