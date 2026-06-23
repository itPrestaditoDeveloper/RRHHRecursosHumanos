using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoIndice
{
    [DisplayName("Crear Tipo de Indice")]
    public class ListarTipoIndiceViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public int Indice { get; set; }
        public StatusSupport Estado { get; set; }
    }
}