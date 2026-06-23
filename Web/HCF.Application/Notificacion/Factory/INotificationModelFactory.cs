using HCF.Application.Notificacion.Command.GenerarNotificacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCF.Application.Notificacion.Factory
{
    public interface INotificationModelFactory
    {
        IGenerarNotificacion GetInstance(string tipoNotificacion);
    }
}
