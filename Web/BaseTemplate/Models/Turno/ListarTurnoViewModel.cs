using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BaseTemplate.Classes.Reflection;
using System.ComponentModel;

namespace BaseTemplate.Models.Turno
{
    [DisplayName("Turnos")]
    public class ListarTurnoViewModel
    {
        public int Id { get; set; }
        [DisplayName("Descripcion")]
        public string Descripcion { get; set; }
        [DisplayName("Hora de entrada")]
        public System.TimeSpan HoraEntrada { get; set; }
        [DisplayName("Hora de salida")]
        public System.TimeSpan HoraSalida { get; set; }

        [DisplayName( "Total Horas Ordinarias del Turno")]
        public int TotalHorasOrdinarias { get; set; }

        public bool Estado { get; set; }
    }
}