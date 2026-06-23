using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Ingresos
{
    [DisplayName("Editar ingresos")]

    public class EditarIngresosViewModel
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }
        [Display(Name = "Leyenda")]
        public string Leyenda { get; set; }
        public List<EditarDetalleIngresosViewModel> DetalleIngresos { get; set; }
    }
}