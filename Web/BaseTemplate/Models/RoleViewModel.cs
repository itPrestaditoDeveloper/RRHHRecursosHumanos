using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models
{
    public class RoleViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Name Role")]
        public string Name { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Description")]
        public string Description { get; set; }

        public bool Active { get; set; }

    }

    public class RolesPrivilegeViewModel
    {
        public string NamePrivilege { get; set; }
        public string IdPrivilege { get; set; }
        public bool HasPrivilege { get; set; }
        public string NameApplication { get; set; }
    }


}