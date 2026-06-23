using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Deducciones
{
    public class EditarDetalleDeduccionViewModel
    {
        public int IdDetalleDeduccion { get; set; }
        public string Descripcion { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Monto { get; set; }
        public bool EsPorcentaje { get; set; }
        public bool EsMonto { get; set; }
    }
}