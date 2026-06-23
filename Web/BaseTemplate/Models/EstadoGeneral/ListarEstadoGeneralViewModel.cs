using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.EstadoGeneral
{
    [DisplayName("Estado General")]
    public class ListarEstadoGeneralViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}