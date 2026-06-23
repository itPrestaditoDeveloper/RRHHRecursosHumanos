using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace BaseTemplate.Models.TipoContrato
{
    [DisplayName("Crear Tipo de contrato")]
    public class CrearTipoContratoViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
    }
}