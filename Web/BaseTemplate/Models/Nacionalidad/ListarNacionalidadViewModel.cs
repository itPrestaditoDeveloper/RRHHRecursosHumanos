using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Nacionalidad
{
    [DisplayName("Listar Nacionalidad")]
    public class ListarNacionalidadViewModel
    {
        public int Id { get; set; }
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        [Display(Name = "Formato Identidad")]
        public string FormatoIdentidad { get; set; }
        [Display(Name = "Formato Telefonico")]
        public string FormatoTelefono { get; set; }
        public StatusSupport Estado { get; set; }
    }
}