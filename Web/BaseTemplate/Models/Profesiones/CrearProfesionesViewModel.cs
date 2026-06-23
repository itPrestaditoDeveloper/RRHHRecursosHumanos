using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Profesiones
{
    [DisplayName("Crear profesion")]

    public class CrearProfesionesViewModel
    {

        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        public DropdownListSupport NivelEducativo { get; set; }
    }
}