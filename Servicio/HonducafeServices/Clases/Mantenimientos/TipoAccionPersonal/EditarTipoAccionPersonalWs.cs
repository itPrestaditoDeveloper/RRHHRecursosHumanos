using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoAccionPersonal
{
    public class EditarTipoAccionPersonalWs:CrearTipoAccionPersonalWs
    {
        public int IdAccionPersonal { get; set; }
        public string ModificadoPor { get; set; }
        public bool EstadoTipoAccionPersonal { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}