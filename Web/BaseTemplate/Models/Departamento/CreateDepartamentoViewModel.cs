using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Departamento
{
    [DisplayName("Crear Departamento")]
    public class CreateDepartamentoViewModel
    {
        
        public int Id { get; set; }
        [Required]
        [Display(Name = "Departamento")]
        public string name { get; set; }
        [Display(Name = "Area")]
        public DropdownListSupport Area { get; set; }
    }
}