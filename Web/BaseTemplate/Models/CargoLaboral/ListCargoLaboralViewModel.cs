using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.CargoLaboral
{
    [DisplayName("Listar Cargo laboral")]
    public class ListCargoLaboralViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Cargo")]
        public string DescripcionCargoLaboral { get; set; }
        [Display(Name = "Departamento")]
        public string DescripcionDepartamento { get; set; }
        [Display(Name = "Area")]
        public string DescripcionArea { get; set; }
        [Display(Name = "Estado")]
        public StatusSupport Estado { get; set; }
    }
}