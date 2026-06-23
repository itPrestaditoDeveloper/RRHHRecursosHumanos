using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Departamento
{
    [DisplayName("Listar Departamentos")]
    public class ListDepartamentoViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Departamento")]
        public string name { get; set; }
        [Display(Name = "Area")]
        public string nameArea { get; set; }
        [Display(Name = "Estado")]
        public StatusSupport Estado { get; set; }
    }
}