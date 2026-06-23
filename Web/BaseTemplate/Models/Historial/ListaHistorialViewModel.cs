using BaseTemplate.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Historial
{
    public class ListaHistorialViewModel
    {
        public System.DateTime FechaModificacion { get; set; }
        public decimal MontoPorHora { get; set; }
        public decimal Monto { get; set; }
        public System.DateTime FechaInicio { get; set; }


    }
}