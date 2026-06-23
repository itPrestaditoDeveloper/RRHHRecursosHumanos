using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.UI.WebControls;

namespace BaseTemplate.Models.ConfiguracionHorasExtras
{
    [DisplayName("Crear nueva configuracion de horas extras")]
    public class CrearConfiguracionHorasExtrasViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        [Required]
        [Range(0, 100)]
        [Display(Name = "Porcentaje")]
        public decimal Porcentaje { get; set; }

        [Required]
        [Display(Name = "Monto")]
        public decimal Monto { get; set; }

    }
}