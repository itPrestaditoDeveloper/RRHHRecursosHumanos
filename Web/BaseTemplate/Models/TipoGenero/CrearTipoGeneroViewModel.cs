using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoGenero
{
    [DisplayName("Crear Genero")]
    public class CrearTipoGeneroViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Genero")]
        public string Descripcion { get; set; }
    }
}