using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoCalculo
{
    [DisplayName("Crear Tipo de Calculo")]
    public class CrearTipoCalculoViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Descripcion { get; set; }
        
    }
}