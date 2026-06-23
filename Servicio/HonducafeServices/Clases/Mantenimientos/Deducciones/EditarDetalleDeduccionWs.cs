using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Deducciones
{
    public class EditarDetalleDeduccionWs
    {
        public int IdDetalleDeduccion { get; set; }
        public string Descripcion { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Monto { get; set; }
        public string ModificadoPor { get; set; }
    }
}