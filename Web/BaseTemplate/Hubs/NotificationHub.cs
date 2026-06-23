using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Microsoft.AspNet.SignalR;
using BaseTemplate.Models.Hubs;
using BaseTemplate.Common;

namespace BaseTemplate.Hubs
{
    public class NotificationHub : Hub
    {
        public void SendGeneralNotification(NotificationHubs notification)
        {
            Clients.All.AddNotificationToPage(notification);
        }

        public void SendMarkingNotification(NotificationHubs notification, int idMarking)
        {
            Clients.All.AddNotificationToPageInDropdown(notification);
        }


        public void SendRefreshInbox()
        {
           // Clients.Users(ConfiguracionesManager.ObtenerUsuariosConPrivilegio("rrhh_AccesoNotificaciones")).reloadInbox();
        }

        public void SendCantidadInboxPendientes()
        {
          //  Clients.Users(ConfiguracionesManager.ObtenerUsuariosConPrivilegio("rrhh_AccesoNotificaciones")).reloadInbox();
        }




    }
}