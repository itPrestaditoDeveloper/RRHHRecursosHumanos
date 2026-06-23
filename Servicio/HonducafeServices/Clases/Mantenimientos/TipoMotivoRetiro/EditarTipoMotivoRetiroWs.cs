using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoMotivoRetiro
{
    public class EditarTipoMotivoRetiroWs:CrearTipoMotivoRetiroWs
    {
        public int IdTipoMotivoRetiro { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoTipoMotivoRetiro { get; set; }
    }
}