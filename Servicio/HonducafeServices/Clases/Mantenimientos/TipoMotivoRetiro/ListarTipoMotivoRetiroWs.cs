using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoMotivoRetiro
{
    public class ListarTipoMotivoRetiroWs
    {
        public int Pk_IdTipoMotivoRetiro { get; set; }
        public string Descripcion { get; set; }
        public bool EstadoTipoMotivoRetiro { get; set; }
    }
}