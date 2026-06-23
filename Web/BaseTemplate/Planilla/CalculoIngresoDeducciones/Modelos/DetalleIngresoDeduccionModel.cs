using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Planilla.Modelos
{
    public class DetalleIngresoDeduccionModel
    {
        public int Pk_IdDetalleIngresos { get; set; }
        public int Fk_IdIngresos { get; set; }
        public decimal? Porcentaje { get; set; }
        public decimal? Monto { get; set; }
        public decimal? MontoInicial { get; set; }
        public decimal? MontoFinal { get; set; }

    }
}