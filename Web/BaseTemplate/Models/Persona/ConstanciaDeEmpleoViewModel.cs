using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class ConstanciaDeEmpleoViewModel
    {
        public string Nombre { get; set; }
        public string Identidad { get; set; }
        public DateTime FechaInicioContratacion { get; set; }
        public DateTime FechaFinalizacionContrato { get; set; }
        public string Labora { get; set; }
        public string Area { get; set; }
        public decimal Sueldo { get; set; }

        public string DescripcionTiempoLaborado { get; set; }
    }
}