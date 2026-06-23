using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Reportes.Planilla
{
    public class RptDetalleIngresoDeduccionModel
    {
        public int IdDetallePlanilla { get; set; }
        public string Descripcion { get; set; }
        public decimal Valor { get; set; }

        public string DescripcionTotal { get; set; }
        public decimal Total { get; set; }
    }
}