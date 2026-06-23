using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoAccionPersonal
{
    public class ListarTipoAccionPersonalWs
    {
        public int Pk_IdTipoAccionPersonal { get; set; }
        public string Descripcion { get; set; }
        public bool EstadoTipoAccionPersonal { get; set; }
    }
}