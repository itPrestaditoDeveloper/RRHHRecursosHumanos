using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestamo
{
    public class CrearAbonoPrestamoViewModel
    {

        public int Pk_IdPrestamo { get; set; }
        public string Empleado { get; set; }

        public DateTime FechaSolicitud { get; set; }

        public decimal MontoSolicitado { get; set; }
        public decimal SaldoActual { get; set; }

        [Required]
        [Display(Name = "Monto de Abono")]
        public decimal MontoAbono { get; set; }

        [Required]
        public string Observacion { get; set; }

       
    }
}