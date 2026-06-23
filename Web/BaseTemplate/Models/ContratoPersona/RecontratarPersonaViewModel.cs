using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.ContratoPersona
{
    public class RecontratarPersonaViewModel
    {
        //Informacion
        public int IdEmpleado { get; set; }

        [DisplayName("Nombre del Empleado")]
        public string Nombre { get; set; }

        [DisplayName("Cargo Laboral")]
        public string CargoLaboral { get; set; }

        [Required]
        [DisplayName("Fecha Inicial")]
        public DateTime FechaContratacionInicial { get; set; }

        [Required]
        [DisplayName("Fecha Final")]
        public Nullable<DateTime> FechaContratacionFinal { get; set; }

        [Required]
        [DisplayName("Salario")]
        public decimal Salario { get; set; }

        public string Turno { get; set; }
        [Required]
        [DisplayName("Tipo de Contrato")]
        public string TipoContrato { get; set; }

        [Required]
        [DisplayName("Tipo de Planilla")]
        public int IdTipoPlanilla { get; set; }

        //Input
        [Required]
        [DisplayName("Tipo de Contrato")]
        public int IdTipoContrato { get; set; }

        [Required]
        [DisplayName("Cargo Laboral")]
        public int IdCargoLaboral { get; set; }

        [Required]
        [DisplayName("Turno")]
        public int IdTurno { get; set; }

        [Required]
        [DisplayName("Observacion")]
        public string Observacion { get; set; }

        //helpers
        public int IdTipoContratoTemporal { get; set; }










    }
}