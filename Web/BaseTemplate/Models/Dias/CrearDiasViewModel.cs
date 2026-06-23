using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Dias
{
    [DisplayName("Crear Dia")]
    public class CrearDiasViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Descripcion { get; set; }
        public DropdownListSupport Indice { get; set; }
    }
}