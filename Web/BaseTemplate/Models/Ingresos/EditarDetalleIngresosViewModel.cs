using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Ingresos
{
    public class EditarDetalleIngresosViewModel
    {
        public int IdDetalleIngresos { get; set; }
        public string Descripcion { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Monto { get; set; }
        public bool EsPorcentaje { get; set; }
        public bool EsMonto { get; set; }

    }
}