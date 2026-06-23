using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Ingresos
{
    public class EditarIngresosWs
    {
        public int IdIngreso { get; set; }
        public string ModificadoPor { get; set; }
        public string Descripcion { get; set; }
        public string Leyenda { get; set; }
        public List<EditarDetalleIngresosWs> DetalleIngresos { get; set; }
    }
}