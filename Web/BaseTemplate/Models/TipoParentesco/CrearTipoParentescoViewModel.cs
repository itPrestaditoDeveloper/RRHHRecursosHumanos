using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BaseTemplate.Models.TipoParentesco
{
    [DisplayName("Crear Tipo de parentesco")]
    public class CrearTipoParentescoViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripcion")]
        public string Descripcion { get; set; }
    }
}