using BaseTemplate.Classes.Reflection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoNotificacion
{
    [DisplayName("Listar Tipo de Notificaciones")]
    public class ListarTipoNotificacionViewModel
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        [Display(Name = "Icono de Notificacion")]
        public string IconoClase { get; set; }
        public string Privilegio { get; set; }
        [Display(Name = "Plantilla Titulo")]
        public string PlantillaTitulo { get; set; }
        [Display(Name = "Plantilla Mensaje")]
        public string PlantillaCuerpoDelMensaje { get; set; }
        public StatusSupport Estado { get; set; }
    }
}