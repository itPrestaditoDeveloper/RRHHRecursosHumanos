using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Basculas.Ubicaciones
{
    public class EditUbicacionesWS
    {
        public int IdUbicacion { get; set; }
        public string NombreUbicacion { get; set; }
        public string EstadoUbicacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }

    }
}