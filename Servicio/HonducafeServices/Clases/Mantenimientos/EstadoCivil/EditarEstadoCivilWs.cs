using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.EstadoCivil
{
    public class EditarEstadoCivilWs:CrearEstadoCivilWs
    {
        public int Id { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }
        public bool EstadoEstadoCivil { get; set; }
    }
}