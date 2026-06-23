using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class AntecedentesPorPersonaViewModel
    {
        public int IdAntecedentesPorPersona { get; set; }
        public string Empresa { get; set; }
        public string Telefono { get; set; }
        public int IdTipoEmpresa { get; set; }
        public string TipoEmpresa { get; set; }
        public string Direccion { get; set; }
        public int IdMotivo { get; set; }
        public string Motivo { get; set; }
        public int IdPuesto { get; set; }
        public string Puesto { get; set; }
        public string NombreJefe { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        public DateTime FechaIngreso { get; set; }
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        public DateTime FechaEgreso { get; set; }
        public string DescripcionDeActividades { get; set; }
    }
}