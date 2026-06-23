using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoEmpresa
{
    public class ListarTipoEmpresaWs
    {
        public int Pk_IdTipoEmpresa { get; set; }
        public string Descripcion { get; set; }
        public bool EstadoTipoEmpresa { get; set; }
    }
}