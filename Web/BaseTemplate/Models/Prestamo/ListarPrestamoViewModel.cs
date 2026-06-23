using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Prestamo
{
    public class ListarPrestamoViewModel : CrearPrestamoViewModel
    {
        [Display(Name = "Empleado")]
        public string NombrePersona { get; set; }

        [Display(Name = "Cod Empleado")]
        public int CodEmpleado { get; set; }

        public decimal Saldo { get; set; }

        [Display(Name = "Cuotas Pendientes")]
        public int CuotasPendientes { get; set; }

        public bool Estado { get; set; }

        //[Display(Name = "CesantiaActual")]
        //public decimal CesantiaActual { get; set; }


        public int Fk_IdEstadoGeneral { get; set; }

        [Display(Name = "Estado General")]
        public string EstadoGeneral { get; set; }
     
    }
}