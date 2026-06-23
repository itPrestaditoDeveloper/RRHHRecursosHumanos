using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
namespace BaseTemplate.Models.CentrosEducativos
{
    [DisplayName("Centro Educativo")]
    public class CentroEducativo
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Nombre { get; set; }

        public string NivelEducativo { get; set; }
    }
}