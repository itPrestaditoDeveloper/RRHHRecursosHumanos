using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Configuracion
{
    [DisplayName("Configuraciones")]
    public class ListarConfiguracionesViewModel
    {
        public int Id { get; set; }
        public string Llave { get; set; }
        public string Valor { get; set; }
        public StatusSupport Estado { get; set; }
}
}