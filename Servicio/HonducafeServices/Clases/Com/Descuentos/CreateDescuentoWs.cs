using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Com.Descuentos
{
    public class CreateDescuentoWs
    {
        public int IdDescuento { get; set; }
        public string NombreDescuento { get; set; }
        public int PorcentajeDescuento { get; set; }
        public bool EstadoDescuento { get; set; }
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime FechaModificacion { get; set; }

    }
}