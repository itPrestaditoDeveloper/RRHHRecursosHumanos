using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoPrestamo
{
    [DisplayName("Crear Tipo de Prestamo")]
    public class CrearTipoDePrestamoViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Descripcion { get; set; }
    }
}