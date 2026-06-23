using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Compania
{
    [DisplayName("Crear Compañia")]
    public class CrearCompaniaViewModel
    {
        [Required]
        [Display(Name = "Nombre Compania")]
        public string NombreCompania { get; set; }

        [Required]
        public string CodCentroCosto { get; set; }

        [Display(Name = "Biometrico")]
        public DropdownListSupport IdBiometrico { get; set; }

        

    }
}