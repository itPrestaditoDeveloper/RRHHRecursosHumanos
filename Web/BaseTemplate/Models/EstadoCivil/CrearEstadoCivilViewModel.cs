using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.EstadoCivil
{
    [DisplayName("Crear Estado Civil")]
    public class CrearEstadoCivilViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name ="Descripción")]
        public string Descripcion { get; set; }
    }
}