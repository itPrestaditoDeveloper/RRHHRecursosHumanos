using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.CargoLaboral
{
    [DisplayName("Crear Cargo Laboral")]
    public class CreateCargoLaboralViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Cargo")]
        public string DescripcionCargoLaboral { get; set; }
        [Display(Name = "Departamento")]
        public DropdownListSupport Departamento { get; set; }
    }
}