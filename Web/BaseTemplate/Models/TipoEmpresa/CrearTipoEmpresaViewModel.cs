using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;


namespace BaseTemplate.Models.TipoEmpresa
{
    [DisplayName("Crear Tipo de empresa")]

    public class CrearTipoEmpresaViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }
}