using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TiposDeLlamadosDeAtencion
{
    [DisplayName("Tipos de llamados de atencion")]
    public class ListarTiposDeLlamadosDeAtencionViewModel
    {
        public int Id { get; set; }
        [DisplayName("Descripcion")]
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}