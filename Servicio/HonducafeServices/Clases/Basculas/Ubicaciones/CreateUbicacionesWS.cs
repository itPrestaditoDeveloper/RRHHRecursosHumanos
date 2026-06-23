using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Basculas.Ubicaciones
{
    public class CreateUbicacionesWS
    {
        public int IdUbicacion { get; set; }
        public string NombreUbicacion { get; set; }
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoUbicacion { get; set; }
    }
}