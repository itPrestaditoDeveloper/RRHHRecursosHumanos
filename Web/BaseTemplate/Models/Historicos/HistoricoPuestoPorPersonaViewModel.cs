using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Historicos
{
    public class HistoricoPuestoPorPersonaViewModel
    {
        public string Persona { get; set; }
        public string Puesto { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string CreadoPor { get; set; }
        public string ModificadoPor { get; set; }
        public bool EstadoHistorialPuestoPorPersona { get; set; }
        public string PuestoAnterior { get; set; }
    }
}