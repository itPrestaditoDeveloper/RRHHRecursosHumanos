using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class NivelEducativoPorPersonaWs
    {
        public int IdNivelEducativoPorPersona { get; set; }
        public int IdNivelEducativo { get; set; }
        public int IdProfesion { get; set; }
        public string NivelEducativo { get; set; }
        public int IdCentroEducativo { get; set; }
        public string CentroEducativo { get; set; }
        public string Profesion { get; set; }
        public string CreadoPor { get; set; }
        public bool EstadoNivelEducativoPorPersonaWs { get; set; }
    }
}