using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TiposDeLlamadosDeAtencion
{
    [DisplayName("Crear Tipo llamado de Atencion")]
    public class CrearTiposDeLlamadosDeAtencionViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Descripcion { get; set; }
    }
}