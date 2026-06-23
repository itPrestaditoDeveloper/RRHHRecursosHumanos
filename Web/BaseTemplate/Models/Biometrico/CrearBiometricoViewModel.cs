using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Biometrico
{
    [DisplayName("Crear biometrico")]

    public class CrearBiometricoViewModel
    {

        public int Id { get; set; }        
        [Required]
        [Display(Name = "CodigoBiometrico")]
        public string CodigoBiometrico { get; set; }

        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required]
        [Display(Name = "IP")]
        public string Ip { get; set; }

        [Required]
        [Display(Name = "Puerto")]
        public int NumeroPuerto { get; set; }

        [Required]
        [Display(Name = "Mac Address")]
        public MaskedImputSupport MacAddres { get; set; }

        

    }
}