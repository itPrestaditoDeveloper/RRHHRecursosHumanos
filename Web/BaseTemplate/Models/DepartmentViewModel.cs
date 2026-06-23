using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Department Name")]
        public string Name { get; set; }

        [Required]
        [Display(Name ="Company")]
        [Range(1, int.MaxValue, ErrorMessage = "Seleccione una Company")]
        public int IdCompany { get; set; }
        public bool Active { get; set; }
    }

    public class ListDepartmentViewModel : DepartmentViewModel
    {
        [Display(Name = "Company")]
        public string NameCompany { get; set; }
       
    }
}