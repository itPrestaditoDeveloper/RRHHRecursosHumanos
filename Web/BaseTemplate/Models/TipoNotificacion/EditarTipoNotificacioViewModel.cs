using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace BaseTemplate.Models.TipoNotificacion
{
    [DisplayName("Editar Tipo de Notificacion")]
    public class EditarTipoNotificacioViewModel : CrearTipoNotificacionViewModel
    {
        public int Id { get; set; }
    }
}