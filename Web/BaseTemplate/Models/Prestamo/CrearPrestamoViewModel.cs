using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestamo
{
    public class CrearPrestamoViewModel
    {

        public int Pk_IdPrestamo { get; set; }
        [Required]
        [Display(Name = "Seleccionar Tipo Prestamo")]
        public int Fk_IdTipoPrestamo { get; set; }

        [Required]
        [Display(Name = "Seleccionar Empleado")]
        public int Fk_IdPersona { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        [Display(Name = "Fecha Solicitud")]
        public DateTime FechaSolicitud { get; set; }

        [Required]
        [Display(Name = "Monto Solicitado")]
        public decimal MontoSolicitado { get; set; }

        [Required]
        [Display(Name = "Intereses")]
        public decimal Interes { get; set; }

        [Required]
        [Display(Name = "Monto Total a Pagar")]
        public decimal MontoTotalAPagar { get; set; }

        [Required]
        [Display(Name = "Cantidad de Cuotas")]
        public decimal NumeroDeCuotas { get; set; }

        [Required]
        [Display(Name = "Total Cuota a pagar en Planilla")]
        public decimal MontoDeCuota { get; set; }

        [Required]
        [Display(Name = "Razon del prestamo")]
        public string Razon { get; set; }

        [Display(Name = "Permitir Monto Mayor a Prestaciones")]
        public bool ConfirmaMontoMayorAPrestaciones { get; set; }

        public bool EsEditar { get; set; }

        [Required]
        [Display(Name = "Aprobado Por")]
        public string AprobadoPor { get; set; }
        public DateTime FechaAprobacion { get; set; }

        [Required]
        public string Observaciones { get; set; }



    }
}