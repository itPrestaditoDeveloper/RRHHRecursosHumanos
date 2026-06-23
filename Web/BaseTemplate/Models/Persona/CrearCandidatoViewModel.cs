using BaseTemplate.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class CrearCandidatoViewModel
    {
        [Display(Name ="Telefono fijo")]
        public string TelefonoFijo { get; set; }
        [Display(Name = "Estatus del Recursos")]
        [Required]
        public int IdTipoPersona { get; set; }
        [MultiLanguage(3576)]
        [Required]
        public string Nombre { get; set; }
        [Required]
        [MultiLanguage(3643)]
        public string Apellido { get; set; }
        [Display(Name = "Numero identidad")]
        [Required]
        public string NumeroIdentidad { get; set; }
        [Display(Name = "Direccion")]
        [Required]
        public string Direccion { get; set; }
        [Display(Name = "Telefono movil")]
        [Required]
        public string TelefonoMovil { get; set; }

        [Display(Name = "Fecha nacimiento")]
        [Required]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        public DateTime FechaNacimiento { get; set; }

        [Display(Name = "Fotografia")]
        public HttpPostedFileBase Fotografia { get; set; }

        [Display(Name = "Posee vehiculo")]
        [Required]
        public bool PoseeVehiculo { get; set; }

        [Display(Name = "Genero")]
        [Required]
        public int IdGenero { get; set; }

        [Display(Name = "Estado civil")]
        [Required]
        public int IdEstadoCivil { get; set; }

        [Display(Name = "Nacionalidad")]
        [Required]
        public int IdNacionalidad { get; set; }

        public bool EstadoContrato { get; set; }

        public List<NivelEducativoPorPersonaViewModel> NivelesEducativosPorPersona { get; set; }

        public List<FamiliaresPorPersonaViewModel> FamiliaresPorPersona { get; set; }

        public List<AntecedentesPorPersonaViewModel> AntecedentesPorPersona { get; set; }

        public List<ParientesPorPersonaViewModel> ParientesPorPersona { get; set; }

        public List<ReferenciasLaboralesPorPersonaViewModel> ReferenciasLaboralesPorPersona { get; set; }
        public List<IdiomasPorPersonaViewModel> IdiomasPorPersona { get; set; }
        public EnfermedadesPorPersonaViewModel Enfermedades { get; set; }

        public string ContactoEmergencia { get; set; }
        public string ParentezcoEmergencia { get; set; }
        public string TelefonoEmergencia { get; set; }
    }
}