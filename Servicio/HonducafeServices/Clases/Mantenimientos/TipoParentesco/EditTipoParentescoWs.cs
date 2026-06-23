using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoParentesco
{
    public class EditTipoParentescoWs:CrearTipoParentescoWs
    {
        public int Id { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoTipoParentesco { get; set; }
    }
}