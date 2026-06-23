using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoPlanilla
{
    [DisplayName("Tipo de planilla")]
    public class ListarTipoPlanillaViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}