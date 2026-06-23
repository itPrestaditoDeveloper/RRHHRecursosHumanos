using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.ResumenHorasTrabajadas.Models
{
   public class ListaResumentHorasTrabajadasModel
    {
        public int IdEmpleado { get; set; }
        public string Empleado { get; set; }
        public DateTime FechaHoraIngreso { get; set; }
        public DateTime? FechaHoraSalida { get; set; }
        public DateTime? FechaHoraIngresoRedondeada { get; set; }
        public DateTime? FechaHoraSalidaRedondeada { get; set; }

        public bool Estado { get; set; }
        public int Id { get; set; }
    }
}
