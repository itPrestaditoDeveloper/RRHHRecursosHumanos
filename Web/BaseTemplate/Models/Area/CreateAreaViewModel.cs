using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Area
{
    [DisplayName("Crear Area")]
    public class CreateAreaViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name ="Area")]
        public string name { get; set; }
        //[Display(Name = "Compañia")]
        //public DropdownListSupport Compania { get; set; }
    }
}