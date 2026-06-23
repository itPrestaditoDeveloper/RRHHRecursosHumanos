using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class DeduccionesPorPersonaViewModel
    {
        public int IdDeduccionesPorPersona { get; set; }
        public int IdDeduccion { get; set; }
        public string Descripcion { get; set; }
        public string Leyenda { get; set; }
        public bool EsAcumulativo { get; set; }
    }
}