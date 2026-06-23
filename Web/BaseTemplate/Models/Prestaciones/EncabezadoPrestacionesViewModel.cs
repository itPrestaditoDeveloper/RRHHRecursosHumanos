using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestaciones
{
    public class EncabezadoPrestacionesViewModel
    {
        [DisplayName("Fecha de Retiro")]
        public DateTime FechaRetiro { get; set; }

        [DisplayName("Fecha de Anuncio de Retiro")]
        public DateTime FechaAnuncio { get; set; }

        [DisplayName("Seleccionar Empleado")]
        public int IdEmpleado { get; set; }

        [DisplayName("Seleccionar Tipo de Retiro")]
        public int IdTipoRenuncia { get; set; }

        [DisplayName("Porcentaje a Pagar")]
        public int PorcentajeAPagar { get; set; }
    }
}