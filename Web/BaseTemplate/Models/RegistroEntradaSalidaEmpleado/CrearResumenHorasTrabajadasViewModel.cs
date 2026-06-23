using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.RegistroEntradaSalidaEmpleado
{
    public class CrearResumenHorasTrabajadasViewModel
    {

        public int Pk_IdResumenHorasTrabajadas { get; set; }

        public int Fk_IdEmpleado { get; set; }

        [Display(Name = "Fecha de Ingreso")]
        public System.DateTime FechaHoraIngreso { get; set; }

        [Display(Name = "Fecha de salida")]
        public System.DateTime FechaHoraSalida { get; set; }

        [Required]
        [Display(Name = "Fecha Ingreso")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        public System.DateTime FechaHoraIngresoRedondeada { get; set; }

        [Required]
        [Display(Name = "Fecha Salida")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        public System.DateTime FechaHoraSalidaRedondeada { get; set; }

        [Display(Name = "Hora de salida")]
        public TimeSpan HoraSalida { get; set; }

        [Display(Name = "Hora de Entrada")]
        public TimeSpan HoraEntrada { get; set; }

        [Required]
        [Display(Name ="Seleccionar Turno: ")]
        public int Fk_IdTurno { get; set; }

        [Required]
        [Display(Name = "Seleccionar Tipo de Registro Diario: ")]
        public int Fk_IdTipoRegistroDiario { get; set; }

        public string Observaciones { get; set; }


        public bool ConHorasExtrasCalculadas { get; set; }

    }
}