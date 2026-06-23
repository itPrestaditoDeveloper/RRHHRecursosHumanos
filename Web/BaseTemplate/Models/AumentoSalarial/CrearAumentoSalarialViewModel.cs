using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.AumentoSalarial
{
    public class CrearAumentoSalarialViewModel
    {
        public int Pk_IdAumentoSalarial { get; set; }
        [Required]
        [Display(Name ="Seleccionar Empleado")]
        public int Fk_IdEmpleado { get; set; }

        [Required]
        [Display(Name = "Fecha de Solicitud")]
        public DateTime FechaSolicitud { get; set; }

        [Required]
        [Display(Name = "Monto de Aumento")]
        public decimal MontoAumento { get; set; }

        [Required]
        [Display(Name = "Fecha Inicial")]
        public DateTime FechaAplicable { get; set; }


        public int Fk_IdEstado { get; set; }


        public string Observacion { get; set; }

        [Display(Name = "Documento")]
        public HttpPostedFileBase DocumentoAumento { get; set; }
        public string NombreDocumento { get; set; }

        public bool EsEditar { get; set; }

    }
}