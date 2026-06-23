using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Ingresos
{
    public class ListarDetalleIngresosViewModel
    {
        public int IdDetalleIngresos { get; set; }
        public string Descripcion { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Monto { get; set; }
        public bool Estado { get; set; }
    }
}