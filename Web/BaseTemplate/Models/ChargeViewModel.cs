using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models
{
    public class ChargeViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Charge Name")]
        public string Name { get; set; }

        [Required]
        [Display(Name = " Department")]
        public int IdDepartment { get; set; }

        public bool Active { get; set; }
    }

    public class ListChargeViewModel : ChargeViewModel
    {
        [Display(Name = " Department")]
        public string NameDepartment { get; set; }
    }
}