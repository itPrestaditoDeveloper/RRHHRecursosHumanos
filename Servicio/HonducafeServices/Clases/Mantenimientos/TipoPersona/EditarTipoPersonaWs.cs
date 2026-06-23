using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoPersona
{
    public class EditarTipoPersonaWs:CrearTipoPersonaWs
    {
        public int Id { get; set; }
        public string ModificadoPor { get; set; }
        public bool EstadoTipoPersona { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}