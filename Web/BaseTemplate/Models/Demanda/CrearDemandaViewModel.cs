using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Demanda
{
    public class CrearDemandaViewModel
    {
        public int Pk_IdDemanda { get; set; }

        [Display(Name ="Observacion")]
        public string Observacion { get; set; }

        [Required]
        [Display(Name = "Tipo de Demanda")]
        public int Fk_IdTipoDemanda { get; set; }

        [Required]
        [Display(Name = "Persona")]
        public int Fk_IdPersona { get; set; }

        [Required]
        [Display(Name = "Monto")]
        public decimal Monto { get; set; }

        [Required]
        [Display(Name = "Fecha Reportado")]
        public DateTime FechaReportada { get; set; }

        [Required]
        [Display(Name = "Fecha de Inicio")]
        public DateTime FechaInicioDemanda { get; set; }

        [Required]
        [Display(Name = "Documento Adjunto")]
        public HttpPostedFileBase DocumentoAdjunto { get; set; }

        public string NombreDocumento { get; set; }

        public bool EsEditar { get; set; }

    }
}