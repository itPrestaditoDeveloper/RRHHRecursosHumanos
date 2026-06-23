using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class IngresosPorPersonaViewModel
    {
        public int IdIngresosPorPersona { get; set; }
        public int IdIngreso { get; set; }
        public string Descripcion { get; set; }
        public string Leyenda { get; set; }
    }
}