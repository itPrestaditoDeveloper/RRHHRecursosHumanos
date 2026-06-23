using BaseTemplate.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Persona
{
    public class ListarPersonaViewModel
    {
       
        public int IdPersona { get; set; }
     
        public string Nombre { get; set; }

      
        public string NroIdentidad { get; set; }
    
        public string TelefonoMovil { get; set; }
 
        public string TelefonoFijo { get; set; }
       
        public string Genero { get; set; }
      
        public string EstadoCivil { get; set; }
  
        public string Puesto { get; set; }
 
        public string Direccion { get; set; }

        public decimal SueldoBase { get; set; }
        public string NroCuenta { get; set; }

        public bool Estado { get; set; }
        public bool EstadoContratado { get; set; }
        
        public string TipoContrato { get; set; }
        public int IdTipoContrato { get; set; }
        public string TipoPersona { get; set; }

        public int Fk_IdTipoPersona { get; set; }

        [Display(Name="Profesiones")]
        public string Profesiones { get; set; }

        [Display(Name="Historial Empleo")]
        public string HistorialEmpresas { get; set; }

        public int CodigoEmpleado { get; set; }

        public string UrlImagen { get; set; }

        public string Area { get; set; }
        public string Departamento { get; set; }

        public DateTime FechaContratacionInicial { get; set; }

        public DateTime FechaContratacionFinal { get; set; }

        //flags

        public bool ConRegistroHuella { get; set; }

        public int IdBiometrico { get; set; }
        public string NombreBiometrico { get; set; }

        public string InfoBiometrico { get; set; }

        public string NombreTipoPlanilla { get; set; }

        public bool ConHijos { get; set; }
        public bool EsPermanente { get; set; }

        public string CorreoElectronicoLaboral { get; set; }
        public string CorreoElectronicoPersonal { get; set; }
        public string UsuarioCoreSeguridad { get; set; }

        public DateTime FechaNacimiento { get; set; }


    }
}