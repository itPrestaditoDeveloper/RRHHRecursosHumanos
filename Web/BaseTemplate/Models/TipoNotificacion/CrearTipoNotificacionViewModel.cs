using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoNotificacion
{
    [DisplayName("Crear Tipo de Notificacion")]
    public class CrearTipoNotificacionViewModel
    {
     
        [Required]
        [Display(Name ="Descripcion de Tipo Notificacion")]
        public string Descripcion { get; set; }
        [Required]
        [Display(Name = "Privilegio de Usuario")]
        public string Privilegio { get; set; }
        [Required]
        [Display(Name = "Plantilla para Titulo de Notificacion")]
        public string PlantillaTitulo { get; set; }
        [Required]
        [Display(Name = "Plantilla para Mensaje de Notificacion")]
        public string PlantillaCuerpoDelMensaje { get; set; }
        [Required]
        [Display(Name = "Icono de Notificacion")]
        public string IconoClase { get; set; }
    }
}