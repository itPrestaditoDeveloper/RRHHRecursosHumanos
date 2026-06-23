using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Basculas
{
    public class CreateBasculasWS
    {
        public int IdBascula { get; set; }
        public string NombreBascula { get; set; }
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoBascula { get; set; }
    }
}