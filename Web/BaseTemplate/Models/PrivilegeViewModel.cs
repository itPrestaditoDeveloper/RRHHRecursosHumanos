using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models
{
    public class PrivilegeViewModel
    {
        public string Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Name Privilege")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Application")]
        public int IdApp { get; set; }

        public string NameApp { get; set; }

        public bool Active { get; set; }
    }
}