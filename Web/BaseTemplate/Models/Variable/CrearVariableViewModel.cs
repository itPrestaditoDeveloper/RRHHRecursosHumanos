using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Variable
{
    [DisplayName("Crear Variable")]
    public class CrearVariableViewModel
    {
        public int Id { get; set; }
        [Required]
        public string Descripcion { get; set; }
        public string Observacion { get; set; }
        public decimal Monto { get; set; }
    }
}