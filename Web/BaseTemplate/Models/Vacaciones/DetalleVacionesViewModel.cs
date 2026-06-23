using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Vacaciones
{
    public class DetalleVacionesViewModel
    {
        public int IdDetalleVacaciones { get; set; }
        public int IdVacaciones { get; set; }
        public int DiasATomar { get; set; }
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime FechaInicio { get; set; }
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime FechaFinal { get; set; }
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime FechaRegreso { get; set; }
        public int Domingos { get; set; }
        public decimal TotalAPagar { get; set; }
        public string AprobadoPor { get; set; }
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? FechaAprobacion { get; set; }
        public string Observaciones { get; set; }
        public decimal MontoDiasATomar { get; set; }
        public decimal MontoDomingos { get; set; }
        public int AnioLaboral { get; set; }
        public bool EstadoDetalleVacaciones { get; set; }
        public string EstadoGeneral { get; set; }
        public bool EsEstadoAprobado { get; set; }
        public bool EsEstadoCancelado { get; set; }
        public bool VacacionesTrabajadas { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}