using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Basculas.EstadoTransaccion
{
    public class CreateEstadoTransaccionWS
    {
        public int IdEstadoTransaccion { get; set; }
        public string DescripcionTransaccion { get; set; }
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoTransaccionEstado { get; set; }
    }
}