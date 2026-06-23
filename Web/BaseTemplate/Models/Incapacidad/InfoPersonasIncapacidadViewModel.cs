using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Incapacidad
{
    public class InfoPersonasIncapacidadViewModel
    {
        public int IdPersona { get; set; }
        public string NombrePersona { get; set; }
        public string ValueSelect { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string Puesto { get; set; }
        public decimal SalarioBase { get; set; }
    }
}