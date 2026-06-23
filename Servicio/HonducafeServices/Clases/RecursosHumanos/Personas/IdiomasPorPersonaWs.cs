using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class IdiomasPorPersonaWs
    {
        public int IdIdiomaPorPersona { get; set; }
        public int IdIdioma { get; set; }
        public string Nombre { get; set; }
        public string CreadoPor { get; set; }
       
        public bool EstadoIdiomaPorPersonaWs { get; set; }
    }
}