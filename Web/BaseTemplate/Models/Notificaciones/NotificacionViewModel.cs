using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.Notificaciones
{
    public class NotificacionViewModel
    {
        public int Pk_IdNotificacion { get; set; }
        public int Fk_IdTipoNotificacion { get; set; }
        public string Titulo { get; set; }
        public string CuerpoDelMensaje { get; set; }
        public string CreadoPor { get; set; }
        public System.DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public System.DateTime FechaModificacion { get; set; }
        public bool EstadoNotificacion { get; set; }
        public System.DateTime FechaHoraCreada { get; set; }
        public Nullable<int> Fk_IdEmpleado { get; set; }

        public string NombreIcono { get; set; }
        public bool FueLeido { get; set; }
    }
}