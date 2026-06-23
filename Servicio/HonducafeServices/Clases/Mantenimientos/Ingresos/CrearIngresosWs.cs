using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Ingresos
{
    public class CrearIngresosWs
    {
        public string Descripcion { get; set; }
        public string CreadoPor { get; set; }
        public string Leyenda { get; set; }
        public List<CrearDetalleIngresosWs> DetalleIngresos { get; set; }
    }
}