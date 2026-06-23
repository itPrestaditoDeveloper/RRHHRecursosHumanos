using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoAccionPersonal
{
    [DisplayName("Crear Tipo de accion de personal")]
    public class CrearTipoAccionPersonalViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }
}