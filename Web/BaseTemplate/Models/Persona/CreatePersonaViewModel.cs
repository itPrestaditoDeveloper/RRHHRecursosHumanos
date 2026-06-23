using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class CreatePersonaViewModel
    {
        [Required]
        [Display(Name = "Turno")]
        public int IdTurno { get; set; }

        [Required]
        [Display(Name = "Tipo Contrato")]
        public int IdTipoContrato { get; set; }

        [Required]
        [Display(Name = "Tipo Planilla")]
        public int IdTipoPanilla { get; set; }

        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")]
        [Display(Name = "Fecha de Contratación")]
        public DateTime FechaContratacionInicial { get; set; }

        [Display(Name = "Fecha de Contratación Final")]
        public DateTime? FechaContratacionFinal { get; set; }

        [Display(Name = "Contratado")]
        public bool EstadoContrato { get; set; }

        [Required]
        [Display(Name = "Puesto")]
        public int IdPuesto { get; set; }

        [Display(Name = "Sueldo Base")]
        public decimal SalarioBase { get; set; }

        [Display(Name = "Telefono Fijo")]
        public string TelefonoFijo { get; set; }

        [Required]
        [Display(Name = "Estatus del Recursos")]
        public int IdTipoPersona { get; set; }

        [Required]
        [Display(Name = "Nombres")]
        public string Nombre { get; set; }

        [Required]
        [Display(Name = "Apellidos")]
        public string Apellido { get; set; }

        [Required]
        [Display(Name = "Nro. Identidad")]
        public string NumeroIdentidad { get; set; }

        [Required]
        [Display(Name = "Dirección")]
        public string Direccion { get; set; }

        [Required]
        [Display(Name = "Telefono Movil")]
        public string TelefonoMovil { get; set; }

        [Required]
        [Display(Name = "Fecha Nacimiento")]       
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MMMM/yyyy}")] 
        public DateTime FechaNacimiento { get; set; }

        [Display(Name = "Fotografia")]
        public HttpPostedFileBase Fotografia { get; set; }

       
        [Required]
        [Display(Name = "Posee Vehiculo")]
        public bool PoseeVehiculo { get; set; }

        
        [Required]
        [Display(Name = "Genero")]
        public int IdGenero { get; set; }

       
        [Required]
        [Display(Name = "Estado Civil")]
        public int IdEstadoCivil { get; set; }

        [Required]
        [Display(Name = "Nacionalidad")]
        public int IdNacionalidad { get; set; }

        [Required]
        [Display(Name = "Codigo Empleado")]
        public int CodigoEmpleado { get; set; }

        [Required]
        [Display(Name = "Centro de Costo")]
        public int IdCompania { get; set; }

        [Display(Name = "Correo Laboral")]
        public string CorreoElectronicoLaboral { get; set; }

        [Display(Name = "Correo Personal")]
        public string CorreoElectronicoPersonal { get; set; }

        [Display(Name = "Nombre de usuario")]
        public string UsuarioCoreSeguridad { get; set; }



        public List<NivelEducativoPorPersonaViewModel> NivelesEducativosPorPersona { get; set; }

        public List<FamiliaresPorPersonaViewModel> FamiliaresPorPersona { get; set; }

        public List<AntecedentesPorPersonaViewModel> AntecedentesPorPersona { get; set; }

        public List<ParientesPorPersonaViewModel> ParientesPorPersona { get; set; }

        public List<ReferenciasLaboralesPorPersonaViewModel> ReferenciasLaboralesPorPersona { get; set; }
        public List<IngresosPorPersonaViewModel> Ingresos { get; set; }
        public List<DeduccionesPorPersonaViewModel> Deducciones { get; set; }
        public List<DocumentosPorPersonaViewModel> Documentos { get; set; }
        public List<IdiomasPorPersonaViewModel> IdiomasPorPersona { get; set; }
        public EnfermedadesPorPersonaViewModel Enfermedades { get; set; }

        public string ContactoEmergencia { get; set; }
        public string ParentezcoEmergencia { get; set; }
        public string TelefonoEmergencia { get; set; }
    }
}