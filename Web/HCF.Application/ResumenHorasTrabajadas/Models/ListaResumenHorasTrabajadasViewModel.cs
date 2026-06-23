using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.ResumenHorasTrabajadas.Models
{
    public class ListaResumenHorasTrabajadasViewModel
    {
        public int IdEmpleado { get; set; }
        public int CodEmpleado { get; set; }
        public string Empleado { get; set; }
        public DateTime? FechaHoraIngreso { get; set; }
        public DateTime? FechaHoraSalida { get; set; }
        public DateTime? FechaHoraIngresoRedondeada { get; set; }
        public DateTime? FechaHoraSalidaRedondeada { get; set; }

        public bool Confirmado { get; set; }
        public string Observacion { get; set; }

        public int IdTurno { get; set; }
        public string NombreTurno { get; set; }

        public bool Estado { get; set; }
        public int Id { get; set; }

        public string NombreTipoPlanilla { get; set; }

        public decimal SueldoOrdinarioPorDia { get; set; }

        public bool ConsideradoEnPlanilla { get; set; }
        public int Fk_IdTipoRegistroDiario { get; set; }
        public string NombreTipoRegistroDiario { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
