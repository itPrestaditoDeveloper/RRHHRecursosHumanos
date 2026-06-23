using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.TipoContrato
{
    public class EditarTipoContratoWs:CrearTipoContratoWs
    {
        public int Id { get; set; }
        public string ModificadoPor { get; set; }
        public bool EstadoTipoContrato { get; set; }
        public DateTime FechaModificacion { get; set; }
    }
}