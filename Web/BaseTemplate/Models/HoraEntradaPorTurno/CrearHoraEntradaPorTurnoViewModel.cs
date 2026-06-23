using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.HoraEntradaPorTurno
{
    [DisplayName("Crear Hora Entrada Por Turno")]
    public class CrearHoraEntradaPorTurnoViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tipo de Planilla")]
        public DropdownListSupport TipoPlanilla { get; set; }

        [Required]
        [Display(Name = "Hora de Entrada")]
        public System.TimeSpan HoraEntrada { get; set; }

        [Display(Name = "Turno")]
        public DropdownListSupport Turno { get; set; }

    }
}