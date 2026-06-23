using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Vacaciones
{
    public class InformacionMemorandumViewModel
    {
        public string NombreEmpleado { get; set; }
        public DateTime Fecha { get; set; }
        public DateTime FechaInicio { get; set; }
        public int Dias { get; set; }
        public int AniosLaborables { get; set; }
        public DateTime FechaRegreso { get; set; }
    }
}