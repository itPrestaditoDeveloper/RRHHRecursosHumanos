using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Planilla
{
    public class ListaDetallePlanillaParaArchivoElectronicoModel
    {
        public decimal TotalAPagar { get; set; }
        public string NumeroIdentidad { get; set; }
        public string DescripcionPlanilla { get; set; }
        public string NombreEmpleado { get; set; }
        public string NumeroCuenta { get; set; }
        public int IdTipoContrato { get; set; }



    }
}