using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Demanda
{
    public class ListaDemandaViewModel : CrearDemandaViewModel
    {
        public bool Estado { get; set; }
        public string  NombreEmpleado { get; set; }
        public int CodEmpleado { get; set; }
        public string DescripcionTipoDemanda { get; set; }

    }
}