using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Historicos
{
    public class HistoricoContratoPorPersonaViewModel
    {
        public int Pk_IdHistoricoContratoPorEmpleado { get; set; }
        public string TipoContrato { get; set; }
        public DateTime FechaModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string CreadoPor { get; set; }
        public string ModificadoPor { get; set; }
        public bool EstadoHistoricoContratoPorPersona { get; set; }

        public Nullable<System.DateTime> FechaInicio { get; set; }
        public Nullable<System.DateTime> FechaFinal { get; set; }

    }
}