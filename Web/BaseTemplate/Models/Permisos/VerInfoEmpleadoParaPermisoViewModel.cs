using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Permisos
{
    public class VerInfoEmpleadoParaPermisoViewModel
    {
        public int CodidoEmpleado { get; set; }
        public string Puesto { get; set; }
        public string Area { get; set; }

        public int DiasVacacionesDisponibles { get; set; }

    }
}