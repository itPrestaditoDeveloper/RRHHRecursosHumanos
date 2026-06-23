using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using BaseTemplate.Classes.Reflection;
namespace BaseTemplate.Models.TipoParentesco
{
    [DisplayName("Listar Tipo de parentesco")]
    public class ListarTipoParentescoViewModel
    {
        public int Id { get; set; }
        [DisplayName("Descripcion")]
        public string Descripcion { get; set; }
        public StatusSupport Estado { get; set; }

    }
}