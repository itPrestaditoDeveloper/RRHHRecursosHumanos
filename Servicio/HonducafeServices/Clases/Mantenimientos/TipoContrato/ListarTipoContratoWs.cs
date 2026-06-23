using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoContrato
{
    public class ListarTipoContratoWs
    {
        public int idTipoContrato { get; set; }
        public string Descripcion { get; set; }
        public bool EstadoTipoContrato { get; set; }
    }
}