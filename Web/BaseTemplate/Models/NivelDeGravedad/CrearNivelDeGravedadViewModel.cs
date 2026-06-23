using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.NivelDeGravedad
{
    [DisplayName("Crear Nivel de Falta")]
    public class CrearNivelDeGravedadViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Descripcion { get; set; }
        [Required]
        public bool Suspension { get; set; }
    }
}