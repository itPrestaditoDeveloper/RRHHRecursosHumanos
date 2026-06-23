using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Nacionalidad
{
    [DisplayName("Crear Nacionalidad")]
    public class CrearNacionalidadViewModel
    {
        [Display(Name ="Descripción")]
        [Required]
        public string Descripcion { get; set; }
        [Display(Name ="Formato Identidad")]
        [Required]
        public string FormatoIdentidad { get; set; }
        [Display(Name ="Formato Telefonico")]
        [Required]
        public string FormatoTelefono { get; set; }
    }
}