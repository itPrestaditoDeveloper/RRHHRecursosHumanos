using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Deducciones
{
    public class EditarDeduccionViewModel
    {
        public int IdDeduccion { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        [Display(Name = "Leyenda")]
        [Required]
        public string Leyenda { get; set; }
        public bool EsAcumulativo { get; set; }
        public List<EditarDetalleDeduccionViewModel> DetalleDeduccion { get; set; }
    }
}