using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.ConfiguracionHorasExtras
{
    public class ListaAsignarConfiguracionAEmpleadoViewModel
    {
        public int Id { get; set; }
        public string Configuracion { get; set; }
        public bool Seleccionado { get; set; }
    }
}