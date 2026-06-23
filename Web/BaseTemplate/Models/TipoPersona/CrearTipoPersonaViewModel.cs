using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace BaseTemplate.Models.TipoPersona
{
    [DisplayName("Crear Tipo de persona")]
    public class CrearTipoPersonaViewModel
    {
      
        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }
}