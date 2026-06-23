using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoPresuncionDeRiesgos
{
    [DisplayName("Crear Tipo de Presuncion de Riesgo")]
    public class CrearTipoPresuncionDeRiesgosViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }
}