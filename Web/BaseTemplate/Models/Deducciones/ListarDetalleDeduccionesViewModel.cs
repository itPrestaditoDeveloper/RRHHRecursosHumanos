using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Deducciones
{
    public class ListarDetalleDeduccionesViewModel
    {
        public int IdDetalleDeduccion { get; set; }
        public string Descripcion { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Monto { get; set; }
        public bool Estado { get; set; }
    }
}