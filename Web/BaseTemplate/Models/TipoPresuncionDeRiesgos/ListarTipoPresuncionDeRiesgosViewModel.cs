using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoPresuncionDeRiesgos
{
    [DisplayName("Tipos de Presuncion de Riesgos")]
    public class ListarTipoPresuncionDeRiesgosViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }
    }
}