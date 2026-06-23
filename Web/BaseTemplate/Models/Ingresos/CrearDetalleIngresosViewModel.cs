using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Ingresos
{
    public class CrearDetalleIngresosViewModel
    {
        public int IdDetalleIngreso { get; set; }
        [Display(Name = "Monto Inicial")]
        [Required]
        public decimal MontoInicial { get; set; }
        [Display(Name = "Monto Final")]
        public decimal MontoFinal { get; set; }
        [Display(Name = "Porcentaje")]
        public decimal Porcentaje { get; set; }
        [Display(Name = "Monto")]
        public decimal Monto { get; set; }
        public bool EsPorcentaje { get; set; }
        public bool EstadoDetalleIngreso { get; set; }

    }
}