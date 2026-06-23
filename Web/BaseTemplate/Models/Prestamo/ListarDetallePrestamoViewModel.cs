using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestamo
{
    public class ListarDetallePrestamoViewModel
    {
        public int Pk_IdDetallePrestamo { get; set; }
        public Nullable<int> NumeroDeCuota { get; set; }
        public bool Estado { get; set; }
        public decimal Monto { get; set; }
        public int Fk_IdTipoCuota { get; set; }
        public string DescripcionTipoCuota { get; set; }
        public string Observaciones { get; set; }
    }
}