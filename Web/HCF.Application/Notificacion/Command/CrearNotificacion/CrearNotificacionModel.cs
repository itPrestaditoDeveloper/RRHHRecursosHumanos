using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Notificacion.Command.CrearNotificacion
{
   public class CrearNotificacionModel
    {
        public int Pk_IdNotificacion { get; set; }
        public int Fk_IdTipoNotificacion { get; set; }
        public string Titulo { get; set; }
        public string CuerpoDelMensaje { get; set; }
        public string CreadoPor { get; set; }
       
        public Nullable<int> Fk_IdEmpleado { get; set; }
    }
}
