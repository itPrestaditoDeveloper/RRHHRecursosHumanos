using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoInstitucionMedica
{
    [DisplayName("Crear Tipo de Institucion Medica")]
    public class CrearTipoInstitucionMedicaViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }
}