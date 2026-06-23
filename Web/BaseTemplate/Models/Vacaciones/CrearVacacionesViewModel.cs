using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Vacaciones
{
    public class CrearVacacionesViewModel
    {
        public int IdVacaciones { get; set; }
        [Display(Name = "Empleado")]
        public int IdPersona { get; set; }
        public int DiasTomados { get; set; }
        public bool EsEditar { get; set; }
        public DetalleVacionesViewModel DetalleVacaciones { get; set; }
        
    }
}


/*
    
*/