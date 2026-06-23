using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Dias
{
    [DisplayName("Listar Dias")]
    public class ListarDiasViewModel
    {
        public int Id { get; set; }
        public string Dia { get; set; }
        public int Indice { get; set; }
        public StatusSupport Estado { get; set; }
    }
}