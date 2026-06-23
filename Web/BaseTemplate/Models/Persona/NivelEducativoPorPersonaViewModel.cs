using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class NivelEducativoPorPersonaViewModel
    {
        public int IdNivelEducativoPorPersona { get; set; }
        public int IdNivelEducativo { get; set; }
        public int IdProfesion { get; set; }
        public int IdCentroEducativo { get; set; }
        public string CentroEducativo { get; set; }
        public string NivelEducativo { get; set; }
        public string Profesion { get; set; }
    }
}