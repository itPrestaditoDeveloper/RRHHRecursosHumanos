using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Planilla
{
    public class RptComprobantePagoPlanillaModel
    {
        public int IdDetallePlanilla { get; set; }
        public string Encabezado { get; set; }
        public string Titulo { get; set; }
        public string Fecha { get; set; }

        public int CodEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
        public string Identidad { get; set; }
        public string Puesto { get; set; }
        public string Area { get; set; }

        public decimal SalarioOrdinario { get; set; }
        public decimal SalarioExtraOrdinario { get; set; }
        public decimal TotalDevengado { get; set; }
        public decimal TotalDeduccion { get; set; }
        public decimal RecibiConforme { get; set; }

    }
}