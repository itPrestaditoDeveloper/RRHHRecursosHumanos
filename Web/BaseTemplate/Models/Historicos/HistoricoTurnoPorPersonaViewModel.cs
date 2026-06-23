using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Historicos
{
    public class HistoricoTurnoPorPersonaViewModel
    {
        public string Turno { get; set; }
        public string Persona { get; set; }
        public DateTime FechaModificacion { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string CreadoPor { get; set; }
        public string ModificadoPor { get; set; }
        public bool EstadoHistoricoTurnoPorPersona { get; set; }
        public string TurnoAnterior { get; set; }
    }
}