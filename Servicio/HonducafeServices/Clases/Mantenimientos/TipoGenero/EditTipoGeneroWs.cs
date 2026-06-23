using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoGenero
{
    public class EditTipoGeneroWs:CrearTipoGeneroWs
    {
        public int Id { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoTipoGenero { get; set; }
    }
}