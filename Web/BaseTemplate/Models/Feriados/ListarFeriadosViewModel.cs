using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Feriados
{
    [DisplayName("Feriados")]
    public class ListarFeriadosViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        [Display(Name = "Recurrente")]
        public bool EsRecurrente { get; set; }
        public DateTime Fecha { get; set; }
        [Display(Name = "Todo el Dia")]
        public bool EsTodoElDia { get; set; }
        [Display(Name = "Hora de Inicio")]
        public TimeSpan? HoraInicio { get; set; }
        [Display(Name = "Hora Final")]
        public TimeSpan? HoraFinal { get; set; }
        public StatusSupport Estado { get; set; }
    }
}