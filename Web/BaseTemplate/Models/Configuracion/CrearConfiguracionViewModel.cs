using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Configuracion
{
    [DisplayName("Crear Configuracion")]
    public class CrearConfiguracionViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Llave { get; set; }
        [Required]
        public string Valor { get; set; }
    }
}