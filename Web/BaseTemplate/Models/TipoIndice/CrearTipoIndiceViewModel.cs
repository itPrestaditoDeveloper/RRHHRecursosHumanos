using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoIndice
{
    [DisplayName("Crear Tipo de Indice")]
    public class CrearTipoIndiceViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Descripcion { get; set; }
        public DropdownListSupport Indice { get; set; }
    }
}