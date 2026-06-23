using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.CentrosEducativos
{
    [DisplayName("Crear Centro Educativo")]
    public class CrearCentroEducativoViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nivel Educativo")]
        public DropdownListSupport IdNivelEducativo { get; set; }
       

        [Required]
        [Display(Name = "Nombre de Centro Educativo")]
        public string Nombre { get; set; }

        [Required]
        public string Telefono { get; set; }

        [Required]
        public string Direccion { get; set; }
    }
}