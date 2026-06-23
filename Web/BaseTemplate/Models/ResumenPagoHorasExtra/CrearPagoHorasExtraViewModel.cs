using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.ResumenPagoHorasExtra
{
    public class CrearPagoHorasExtraViewModel
    {
        public int Pk_IdResumenPagoHorasExtra { get; set; }
        public int Fk_IdResumenHorasTrabajadas { get; set; }
        public int Fk_IdDetalleTurnoPorDia { get; set; }
        public int CantidadHoras { get; set; }
        public decimal Monto { get; set; }
        public decimal Porcentaje { get; set; }
        public decimal Total { get; set; }
        public bool FuePagado { get; set; }
    }
}