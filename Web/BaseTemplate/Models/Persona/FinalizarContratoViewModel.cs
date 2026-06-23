using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class FinalizarContratoViewModel
    {
        public int IdPersona { get; set; }
        public int IdContrato { get; set; }

        [DisplayName("Empleado")]
        public string NombreEmpleado { get; set; }

        [Required]
        [DisplayName("Tipo de Retiro")]
        public int? IdTipoRetiro { get; set; }

        public string DescripcionTipoRetiro { get; set; }

        [Required]
        [DisplayName("Motivo")]
        public string Motivo { get; set; }
        [Required]
        [DisplayName("Fecha de Retiro")]
        public DateTime FechaRetiro { get; set; }

        [DisplayName("Dias de Preaviso")]
        public int? DiasPreaviso { get; set; }

        public bool TienePrestamoPendiente { get; set; }
        public decimal TotalPrestamoPendiente { get; set; }
        public bool EsContratoPermanente { get; set; }
    }
}