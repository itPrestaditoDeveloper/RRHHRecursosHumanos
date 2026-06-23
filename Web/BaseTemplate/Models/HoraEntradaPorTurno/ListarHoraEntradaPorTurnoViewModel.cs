using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.HoraEntradaPorTurno
{
    [DisplayName("Listar Hora Entrada Por Turno")]
    public class ListarHoraEntradaPorTurnoViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Tipo de Planilla")]
        public string TipoPlanilla { get; set; }

        [Display(Name = "Tipo Hora Asignada")]
        public System.TimeSpan HoraEntrada { get; set; }

        [Display(Name = "Turno Asignado")]
        public string Turno { get; set; }
        public StatusSupport Estado { get; set; }
    }
}