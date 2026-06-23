using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Basculas.TipoTransaccion
{
    public class CreateTipoTransaccionWs
    {
        public int IdTipoTransaccion { get; set; }
        public string DescripcionTipoTransaccion { get; set; }
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoTipoTransaccion { get; set; }

    }
}