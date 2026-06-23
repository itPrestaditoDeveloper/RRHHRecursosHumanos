using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.RecursosHumanos.Personas
{
    public class ReferenciaPorPersonaWs
    {
        public int IdReferenciasLaboralesPorPersona { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }
        public string CreadoPor { get; set; }
        public bool EstadoReferenciaPorPersonaWs { get; set; }
    }
}