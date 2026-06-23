using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Deducciones
{
    public class CrearDetalleDeduccionesViewModel
    {
        [Display(Name = "Descripción")]
        [Required]
        public string Descripcion { get; set; }

        [Display(Name = "Porcentaje")]
        public decimal Porcentaje { get; set; }

        [Display(Name = "Monto")]
        public decimal Monto { get; set; }

        public bool EsPorcentaje { get; set; }
        public bool EsMonto { get; set; }
    }
}