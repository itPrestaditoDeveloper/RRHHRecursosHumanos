using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class GetInfoPersonasViewModel : EditCandidatoViewModel
    {
        [Required]
        [DisplayName("Puesto")]
        public int Fk_IdPuesto { get; set; }
        [Required]
        [DisplayName("Tipo Contrato")]
        public int Fk_IdTipoContrato { get; set; }
        [Required]
        [DisplayName("Tipo Planilla")]
        public int Fk_IdTipoPlanilla { get; set; }
        [Required]
        [DisplayName("Turno")]
        public int Fk_IdTurno { get; set; }
        [Required]
        [DisplayName("Compania")]
        public int Fk_IdCompania { get; set; }
        [Required]
        [DisplayName("Sueldo Base")]
        public decimal SueldoBase { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        public DateTime FechaInicio { get; set; }


        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        public DateTime? FechaSalida { get; set; }

        [Required]
        public int CodigoEmpleado { get; set; }
        

    }
}