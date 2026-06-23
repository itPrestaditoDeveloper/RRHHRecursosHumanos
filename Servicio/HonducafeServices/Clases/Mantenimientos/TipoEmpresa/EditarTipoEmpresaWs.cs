using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoEmpresa
{
    public class EditarTipoEmpresaWs:CrearTipoEmpresaWs
    {
        public int Pk_IdTipoEmpresa { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoTipoEmpresa { get; set; }
    }
}