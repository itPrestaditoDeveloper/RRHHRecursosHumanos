using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class EditPersonasViewModel
    {
        public int IdPersona { get; set; }

        [Display(Name = "Estatus del Recursos")]
        [Required]
        public int IdTipoPersona { get; set; }
        [Display(Name = "Nombres")]
        [Required]
        public string Nombre { get; set; }
        [Required]
        [Display(Name = "Apellidos")]
        public string Apellido { get; set; }
        [Display(Name = "Nro. Identidad")]
        [Required]
        public string NumeroIdentidad { get; set; }
        [Display(Name = "Dirección")]
        [Required]
        public string Direccion { get; set; }
        [Display(Name = "Telefono Movil")]
        [Required]
        public string TelefonoMovil { get; set; }
        [Display(Name = "Telefono Fijo")]
        public string TelefonoFijo { get; set; }
        [Display(Name = "Fecha Nacimiento")]
        [Required]
        public DateTime FechaNacimiento { get; set; }

        [Display(Name = "Fotografia")]
        public HttpPostedFileBase Fotografia { get; set; }
        public string UrlImagen { get; set; }

        [Display(Name = "Posee Vehiculo")]
        [Required]
        public bool PoseeVehiculo { get; set; }
        [Display(Name = "Genero")]
        [Required]
        public int IdGenero { get; set; }
        [Display(Name = "Estado Civil")]
        [Required]
        public int IdEstadoCivil { get; set; }
        [Display(Name = "Contratado")]
        [Required]
        public bool EstadoContrato { get; set; }

        [Display(Name = "Puesto")]
        //[Required]
        public int IdPuesto { get; set; }
        [Display(Name = "Sueldo Base")]
        [Required]
        public decimal SalarioBase { get; set; }

        [Display(Name = "Nacionalidad")]
        [Required]
        public int IdNacionalidad { get; set; }

        [Display(Name = "Turno")]
        public int IdTurno { get; set; }
        [Display(Name = "Tipo Contrato")]
        public int IdTipoContrato { get; set; }

        [Display(Name = "Tipo Planilla")]
        public int IdTipoPanilla { get; set; }

        [Display(Name = "Fecha de Contratación")]
        public DateTime FechaContratacionInicial { get; set; }
        [Display(Name = "Fecha de Contratación Final")]
        public DateTime FechaContratacionFinal { get; set; }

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
        public EnfermedadesPorPersonaViewModel Enfermedades { get; set; }

        public string ContactoEmergencia { get; set; }
        public string ParentezcoEmergencia { get; set; }
        public string TelefonoEmergencia { get; set; }

        public string ObservacionHistoricoPuesto { get; set; }
        public string ObservacionHistoricoSueldo { get; set; }
    }
}