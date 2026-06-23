using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace HonducafeServices.Clases.Mantenimientos.Ingresos
{
    public class ListarIngresosWs
    {
        public string Pk_IdIngresos { get; set; }
        public string Descripcion { get; set; }
        public string Leyenda { get; set; }
        public bool EstadoIngreso { get; set; }
    }
}