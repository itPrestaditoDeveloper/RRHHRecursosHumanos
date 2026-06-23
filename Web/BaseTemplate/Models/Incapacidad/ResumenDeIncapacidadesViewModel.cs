using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Incapacidad
{
    public class ResumenDeIncapacidadesViewModel
    {
        public string Empleado { get; set; }
        public int Dias { get; set; }
        public string Mes { get; set; }
        public int Anio { get; set; }
        public int IdMes { get; set; }
    }
}