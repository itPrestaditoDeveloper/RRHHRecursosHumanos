using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestamo
{
    public class RecalcularPrestamoViewModel
    {
        public int Pk_IdPrestamo { get; set; }

        public decimal MontoSolicitado { get; set; }
        public decimal SaldoActual { get; set; }

        [Required]
        [Display(Name = "Cantidad de Cuotas")]
        public decimal NumeroDeCuotas { get; set; }

        [Required]
        [Display(Name = "Total Cuota Lps.")]
        public decimal Cuota { get; set; }


        [Required]
        public string Observacion { get; set; }

        public string Empleado { get; set; }

    }
}