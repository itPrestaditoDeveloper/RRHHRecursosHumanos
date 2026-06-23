using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Ingresos
{
    public class ListarDetalleIngresosWs
    {
        public int IdDetalleIngresos { get; set; }
        public string Descripcion { get; set; }
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
        public bool Estado { get; set; }
    }
}