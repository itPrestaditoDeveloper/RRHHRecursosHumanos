using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Permisos
{
    public class ListaPermisoViewModel : CrearPermisoViewModel
    {
        public string NombreEmpleado { get; set; }
        public int CodEmpleado { get; set; }
        public string DescripcionTipoPermiso { get; set; }


        public bool Estado { get; set; }
        public Nullable<bool> PermisoAutorizado { get; set; }
    }
}