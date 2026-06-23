using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Variable
{
    [DisplayName("Listar Variable")]
    public class ListarVariableViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public string Observacion { get; set; }
        public decimal Monto { get; set; }
        public StatusSupport Estado { get; set; }
    }
}