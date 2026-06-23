using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Vacaciones
{
    public class ListarVacacionesPorPersonaViewModel
    {
        public int IdVacaciones { get; set; }
        public int CodigoEmpleado { get; set; }
        public string NombreEmpleado { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int TotalDiasLaborables { get; set; }
        public decimal TotalAniosLaborables { get; set; }
        public int TotalDiasTomados { get; set; }
        public int TotalDiasVacacionesDisponibles { get; set; }
        public decimal TotalDiasVacacionesProporcionales { get; set; }
        public List<DetalleVacionesViewModel> DetalleVacaciones { get; set; }
    }
}