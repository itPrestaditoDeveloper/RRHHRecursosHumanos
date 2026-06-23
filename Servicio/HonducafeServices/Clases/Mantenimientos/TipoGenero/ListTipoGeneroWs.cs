using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoGenero
{
    public class ListTipoGeneroWs
    {
        public int Pk_TipoGenero { get; set; }
        public string Descripcion { get; set; }
        public bool EstadoTipoGenero { get; set; }
    }
}