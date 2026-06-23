using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models
{
    public class ConfigurationViewModel
    {

        public int Id { get; set; }
        public  int IdApplication { get; set; }
        public string AppName { get; set; }

        [Required]
        public string NameConfiguration { get; set; }

        [Required]
        public string ValueConfiguration { get; set; }


        public List<ConfigurationViewModel> ListOfConfiguration { get; set; }

    }

  
}