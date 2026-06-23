using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Ingresos
{
    public class InformacionEmpleadoViewModel
    {
        public int IdEmpleado { get; set; }
        public string Empleado { get; set; }
        public List<ListarIngresosViewModel> Ingresos { get; set; }
    }
}