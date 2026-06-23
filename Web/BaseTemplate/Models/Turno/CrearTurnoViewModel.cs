using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace BaseTemplate.Models.Turno
{
    [DisplayName("Crear turno")]
    public class CrearTurnoViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Descripcion")]
        public string Descripcion { get; set; }

        [Display(Name = "Hora de entrada")]
        public TimeSpan HoraEntrada { get; set; }

        [Display(Name = "Hora de salida")]
        public TimeSpan HoraSalida { get; set; }

        [Required]
        [Display(Name = "Total Horas Ordinarias")]
        public Nullable<int> TotalHorasOrdinarias { get; set; }

        public List<CrearDetalleTurnoViewModel> ListaDetalle { get; set; }

        public bool EsEditar { get; set; }


    }
}