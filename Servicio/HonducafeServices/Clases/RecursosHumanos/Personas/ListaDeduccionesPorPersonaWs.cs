using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class ListaDeduccionesPorPersonaWs : DeduccionesPorPersonaWs
    {
        public int IdPersona { get; set; }
        public bool Estado { get; set; }
    }
}